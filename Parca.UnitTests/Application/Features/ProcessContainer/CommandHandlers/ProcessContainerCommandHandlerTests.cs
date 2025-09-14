using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Features.ProcessContainer.CommandHandlers;
using Parca.Application.Features.ProcessContainer.Commands;
using Parca.Domain.Entities;
using Parca.Infrastructure.Services;
using Xunit;

namespace Parca.UnitTests.Application.Features.ProcessContainer.CommandHandlers;

public class ProcessContainerCommandHandlerTests
{
    private readonly IParcelProcessingService _parcelProcessingService;
    private readonly IXmlParserService _xmlParserService;
    private readonly IValidator<ProcessContainerCommand> _validator;
    private readonly ProcessContainerCommandHandler _sut;

    public ProcessContainerCommandHandlerTests()
    {
        _parcelProcessingService = Substitute.For<IParcelProcessingService>();
        _xmlParserService = Substitute.For<IXmlParserService>();
        _validator = Substitute.For<IValidator<ProcessContainerCommand>>();
        var logger = Substitute.For<ILogger<ProcessContainerCommandHandler>>();
        _sut = new ProcessContainerCommandHandler(_parcelProcessingService, _xmlParserService, _validator, logger);
    }

    [Fact]
    public async Task Handle_WithValidXml_ShouldProcessContainerSuccessfully()
    {
        // Arrange
        var xmlContent = @"<?xml version=""1.0""?>
<Container>
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
    <Parcel>
      <Receipient>
        <Name>John Doe</Name>
        <Address>
          <Street>Test Street</Street>
          <HouseNumber>123</HouseNumber>
          <PostalCode>1234AB</PostalCode>
          <City>Test City</City>
        </Address>
      </Receipient>
      <Weight>2.5</Weight>
      <Value>500</Value>
    </Parcel>
  </parcels>
</Container>";

        var command = new ProcessContainerCommand { XmlContent = xmlContent };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var container = new Container
        {
            ContainerId = "12345",
            ShippingDate = new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc),
            Parcels = new List<Parcel>
            {
                new Parcel
                {
                    Id = 1,
                    Weight = 2.5m,
                    Value = 500m,
                    Recipient = new Recipient
                    {
                        Name = "John Doe",
                        Address = new Address
                        {
                            Street = "Test Street",
                            HouseNumber = "123",
                            PostalCode = "1234AB",
                            City = "Test City"
                        }
                    }
                }
            }
        };

        var processingResults = new List<ParcelProcessingResult>
        {
            new ParcelProcessingResult
            {
                Id = 1,
                ParcelId = 1,
                AssignedDepartment = "Regular",
                RequiresInsuranceApproval = false,
                ProcessingNotes = "Assigned to Regular department based on weight (2.5 kg)",
                Parcel = container.Parcels.First()
            }
        };

        _xmlParserService.ParseContainerXmlAsync(xmlContent).Returns(container);
        _parcelProcessingService.ProcessParcelsAsync(container, Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(processingResults); 

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.ContainerId.Should().Be("12345");
        result.Data.ShippingDate.Should().Be(new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc));
        result.Data.ProcessingResults.Should().HaveCount(1);
        result.Data.Summary.Should().NotBeNull();
        result.Data.Summary.TotalParcels.Should().Be(1);
        result.Data.Summary.RegularDepartmentCount.Should().Be(1);
        result.Data.Summary.MailDepartmentCount.Should().Be(0);
        result.Data.Summary.HeavyDepartmentCount.Should().Be(0);
        result.Data.Summary.InsuranceApprovalRequiredCount.Should().Be(0);
        result.Data.Summary.TotalValue.Should().Be(500m);
        result.Data.Summary.TotalWeight.Should().Be(2.5m);

        var processingResult = result.Data.ProcessingResults.First();
        processingResult.RecipientName.Should().Be("John Doe");
        processingResult.Address.Should().Be("Test Street 123, 1234AB Test City");
        processingResult.Weight.Should().Be(2.5m);
        processingResult.Value.Should().Be(500m);
        processingResult.AssignedDepartment.Should().Be("Regular");
        processingResult.RequiresInsuranceApproval.Should().BeFalse();
        processingResult.ProcessingNotes.Should().Be("Assigned to Regular department based on weight (2.5 kg)");
    }

    [Fact]
    public async Task Handle_WithValidationFailure_ShouldReturnFailedResponse()
    {
        // Arrange
        var command = new ProcessContainerCommand { XmlContent = "" };

        var validationErrors = new[]
        {
            new ValidationFailure("XmlContent", "XML content is required")
        };
        var validationResult = new ValidationResult(validationErrors);
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeNull();
        result.Message.Should().Be("Validation Failed");

        await _xmlParserService.DidNotReceive().ParseContainerXmlAsync(Arg.Any<string>());
        await _parcelProcessingService.DidNotReceive().ProcessParcelsAsync(Arg.Any<Container>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithMultipleParcels_ShouldProcessAllParcels()
    {
        // Arrange
        var xmlContent = @"<?xml version=""1.0""?>
<Container>
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
    <Parcel>
      <Receipient><Name>John Doe</Name></Receipient>
      <Weight>0.5</Weight>
      <Value>100</Value>
    </Parcel>
    <Parcel>
      <Receipient><Name>Jane Smith</Name></Receipient>
      <Weight>15.0</Weight>
      <Value>1500</Value>
    </Parcel>
  </parcels>
</Container>";

        var command = new ProcessContainerCommand { XmlContent = xmlContent };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var container = new Container
        {
            ContainerId = "12345",
            ShippingDate = new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc),
            Parcels = new List<Parcel>
            {
                new Parcel
                {
                    Id = 1,
                    Weight = 0.5m,
                    Value = 100m,
                    Recipient = new Recipient { Name = "John Doe" }
                },
                new Parcel
                {
                    Id = 2,
                    Weight = 15.0m,
                    Value = 1500m,
                    Recipient = new Recipient { Name = "Jane Smith" }
                }
            }
        };

        var processingResults = new List<ParcelProcessingResult>
        {
            new ParcelProcessingResult
            {
                Id = 1,
                ParcelId = 1,
                AssignedDepartment = "Mail",
                RequiresInsuranceApproval = false,
                ProcessingNotes = "Assigned to Mail department",
                Parcel = container.Parcels.ElementAt(0)
            },
            new ParcelProcessingResult
            {
                Id = 2,
                ParcelId = 2,
                AssignedDepartment = "Heavy",
                RequiresInsuranceApproval = true,
                ProcessingNotes = "Assigned to Heavy department; High-value parcel requires Insurance approval",
                Parcel = container.Parcels.ElementAt(1)
            }
        };

        _xmlParserService.ParseContainerXmlAsync(xmlContent).Returns(container);
        _parcelProcessingService.ProcessParcelsAsync(container, Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(processingResults);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.ProcessingResults.Should().HaveCount(2);
        result.Data.Summary.TotalParcels.Should().Be(2);
        result.Data.Summary.MailDepartmentCount.Should().Be(1);
        result.Data.Summary.HeavyDepartmentCount.Should().Be(1);
        result.Data.Summary.InsuranceApprovalRequiredCount.Should().Be(1);
        result.Data.Summary.TotalValue.Should().Be(1600m);
        result.Data.Summary.TotalWeight.Should().Be(15.5m);

        result.Data.ProcessingResults.ElementAt(0).AssignedDepartment.Should().Be("Mail");
        result.Data.ProcessingResults.ElementAt(0).RequiresInsuranceApproval.Should().BeFalse();
        result.Data.ProcessingResults.ElementAt(1).AssignedDepartment.Should().Be("Heavy");
        result.Data.ProcessingResults.ElementAt(1).RequiresInsuranceApproval.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WithEmptyParcels_ShouldReturnEmptyResults()
    {
        // Arrange
        var xmlContent = @"<?xml version=""1.0""?>
<Container>
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
  </parcels>
</Container>";

        var command = new ProcessContainerCommand { XmlContent = xmlContent };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var container = new Container
        {
            ContainerId = "12345",
            ShippingDate = new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc),
            Parcels = new List<Parcel>()
        };

        var processingResults = new List<ParcelProcessingResult>();

        _xmlParserService.ParseContainerXmlAsync(xmlContent).Returns(container);
        _parcelProcessingService.ProcessParcelsAsync(container, Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(processingResults);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.ProcessingResults.Should().BeEmpty();
        result.Data.Summary.TotalParcels.Should().Be(0);
        result.Data.Summary.TotalValue.Should().Be(0);
        result.Data.Summary.TotalWeight.Should().Be(0);
    }

    [Fact]
    public async Task Handle_WithNullRecipientAddress_ShouldHandleGracefully()
    {
        // Arrange
        var xmlContent = @"<?xml version=""1.0""?>
<Container>
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
    <Parcel>
      <Receipient>
        <Name>John Doe</Name>
      </Receipient>
      <Weight>2.5</Weight>
      <Value>500</Value>
    </Parcel>
  </parcels>
</Container>";

        var command = new ProcessContainerCommand { XmlContent = xmlContent };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var container = new Container
        {
            ContainerId = "12345",
            ShippingDate = new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc),
            Parcels = new List<Parcel>
            {
                new Parcel
                {
                    Id = 1,
                    Weight = 2.5m,
                    Value = 500m,
                    Recipient = new Recipient { Name = "John Doe", Address = null }
                }
            }
        };

        var processingResults = new List<ParcelProcessingResult>
        {
            new ParcelProcessingResult
            {
                Id = 1,
                ParcelId = 1,
                AssignedDepartment = "Regular",
                RequiresInsuranceApproval = false,
                ProcessingNotes = "Assigned to Regular department",
                Parcel = container.Parcels.First()
            }
        };

        _xmlParserService.ParseContainerXmlAsync(xmlContent).Returns(container);
        _parcelProcessingService.ProcessParcelsAsync(container, Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(processingResults);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.ProcessingResults.Should().HaveCount(1);
        result.Data.ProcessingResults.First().Address.Should().Be("Address not available");
    }

    [Fact]
    public async Task Handle_WithXmlParserException_ShouldReturnFailedResponse()
    {
        // Arrange
        var xmlContent = "invalid xml";
        var command = new ProcessContainerCommand { XmlContent = xmlContent };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        _xmlParserService.ParseContainerXmlAsync(xmlContent).ThrowsAsync(new System.Xml.XmlException("Invalid XML"));

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeNull();
        result.Message.Should().Be("Container processing failed");

        await _parcelProcessingService.DidNotReceive().ProcessParcelsAsync(Arg.Any<Container>(), Arg.Any<int>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithProcessingServiceException_ShouldReturnFailedResponse()
    {
        // Arrange
        var xmlContent = @"<?xml version=""1.0""?>
<Container>
  <Id>12345</Id>
  <ShippingDate>2023-01-15T00:00:00+02:00</ShippingDate>
  <parcels>
    <Parcel>
      <Receipient><Name>John Doe</Name></Receipient>
      <Weight>2.5</Weight>
      <Value>500</Value>
    </Parcel>
  </parcels>
</Container>";

        var command = new ProcessContainerCommand { XmlContent = xmlContent };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var container = new Container
        {
            ContainerId = "12345",
            ShippingDate = new DateTime(2023, 1, 14, 23, 0, 0, DateTimeKind.Utc),
            Parcels = new List<Parcel>
            {
                new Parcel
                {
                    Id = 1,
                    Weight = 2.5m,
                    Value = 500m,
                    Recipient = new Recipient { Name = "John Doe" }
                }
            }
        };

        _xmlParserService.ParseContainerXmlAsync(xmlContent).Returns(container);
        _parcelProcessingService.ProcessParcelsAsync(container, Arg.Any<int>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Processing failed"));

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeNull();
        result.Message.Should().Be("Container processing failed");
    }
}
