using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Features.ParcelApproval.QueryHandlers;
using Parca.Application.Features.ParcelApproval.Queries;
using Parca.Domain.Entities;
using Parca.Persistence.Repositories;
using Xunit;

namespace Parca.UnitTests.Application.Features.ParcelApproval.QueryHandlers;

public class GetPendingApprovalsQueryHandlerTests
{
    private readonly IRepository<ParcelProcessingResult> _processingResultRepository;
    private readonly IRepository<Container> _containerRepository;
    private readonly GetPendingApprovalsQueryHandler _sut;

    public GetPendingApprovalsQueryHandlerTests()
    {
        _processingResultRepository = Substitute.For<IRepository<ParcelProcessingResult>>();
        _containerRepository = Substitute.For<IRepository<Container>>();
        var logger = Substitute.For<ILogger<GetPendingApprovalsQueryHandler>>();
        _sut = new GetPendingApprovalsQueryHandler(_processingResultRepository, _containerRepository, logger);
    }

    [Fact]
    public async Task Handle_WithPendingApprovals_ShouldReturnPendingApprovalsSuccessfully()
    {
        // Arrange
        var query = new GetPendingApprovalsQuery();

        var pendingResults = new List<ParcelProcessingResult>
        {
            new()
            {
                Id = 1,
                ParcelId = 1,
                ContainerId = 1,
                Status = "PendingForApproval",
                AssignedDepartment = "Heavy",
                ProcessingNotes = "High-value parcel requires approval",
                ProcessedAt = DateTime.UtcNow.AddHours(-1),
                Parcel = new Parcel
                {
                    Id = 1,
                    Weight = 15.0m,
                    Value = 1500m,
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
            },
            new()
            {
                Id = 2,
                ParcelId = 2,
                ContainerId = 1,
                Status = "PendingForApproval",
                AssignedDepartment = "Heavy",
                ProcessingNotes = "High-value parcel requires approval",
                ProcessedAt = DateTime.UtcNow.AddHours(-2),
                Parcel = new Parcel
                {
                    Id = 2,
                    Weight = 20.0m,
                    Value = 2000m,
                    Recipient = new Recipient
                    {
                        Name = "Jane Smith",
                        Address = new Address
                        {
                            Street = "Another Street",
                            HouseNumber = "456",
                            PostalCode = "5678CD",
                            City = "Another City"
                        }
                    }
                }
            }
        };

        var containers = new List<Container>
        {
            new Container
            {
                Id = 1,
                ContainerId = "CONTAINER_001"
            }
        };

        _processingResultRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(pendingResults);

        _containerRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(containers);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().HaveCount(2);
        result.Message.Should().Be("Pending approvals retrieved successfully");

        var firstApproval = result.Data.First();
        firstApproval.ParcelId.Should().Be(1);
        firstApproval.ContainerId.Should().Be(1);
        firstApproval.ContainerIdString.Should().Be("CONTAINER_001");
        firstApproval.RecipientName.Should().Be("John Doe");
        firstApproval.Address.Should().Be("Test Street 123, 1234AB Test City");
        firstApproval.Weight.Should().Be(15.0m);
        firstApproval.Value.Should().Be(1500m);
        firstApproval.AssignedDepartment.Should().Be("Heavy");
        firstApproval.ProcessingNotes.Should().Be("High-value parcel requires approval");
        firstApproval.Status.Should().Be("PendingForApproval");

        var secondApproval = result.Data.ElementAt(1);
        secondApproval.ParcelId.Should().Be(2);
        secondApproval.RecipientName.Should().Be("Jane Smith");
        secondApproval.Address.Should().Be("Another Street 456, 5678CD Another City");
        secondApproval.Weight.Should().Be(20.0m);
        secondApproval.Value.Should().Be(2000m);
    }

    [Fact]
    public async Task Handle_WithNoPendingApprovals_ShouldReturnEmptyList()
    {
        // Arrange
        var query = new GetPendingApprovalsQuery();

        var emptyResults = new List<ParcelProcessingResult>();
        var emptyContainers = new List<Container>();

        _processingResultRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(emptyResults);

        _containerRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(emptyContainers);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().BeEmpty();
        result.Message.Should().Be("Pending approvals retrieved successfully");
    }

    [Fact]
    public async Task Handle_WithNullRecipient_ShouldHandleGracefully()
    {
        // Arrange
        var query = new GetPendingApprovalsQuery();

        var pendingResults = new List<ParcelProcessingResult>
        {
            new()
            {
                Id = 1,
                ParcelId = 1,
                ContainerId = 1,
                Status = "PendingForApproval",
                AssignedDepartment = "Heavy",
                ProcessingNotes = "High-value parcel requires approval",
                ProcessedAt = DateTime.UtcNow.AddHours(-1),
                Parcel = null
            }
        };

        var containers = new List<Container>
        {
            new Container
            {
                Id = 1,
                ContainerId = "CONTAINER_001"
            }
        };

        _processingResultRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(pendingResults);

        _containerRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<Container, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<Container, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(containers);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().HaveCount(1);

        var approval = result.Data.First();
        approval.RecipientName.Should().Be("Unknown");
        approval.Address.Should().Be("Address not available");
        approval.Weight.Should().Be(0);
        approval.Value.Should().Be(0);
    }

    [Fact]
    public async Task Handle_WithNullAddress_ShouldHandleGracefully()
    {
        // Arrange
        var query = new GetPendingApprovalsQuery();

        var pendingResults = new List<ParcelProcessingResult>
        {
            new ParcelProcessingResult
            {
                Id = 1,
                ParcelId = 1,
                ContainerId = 1,
                Status = "PendingForApproval",
                AssignedDepartment = "Heavy",
                ProcessingNotes = "High-value parcel requires approval",
                ProcessedAt = DateTime.UtcNow.AddHours(-1),
                Parcel = new Parcel
                {
                    Id = 1,
                    Weight = 15.0m,
                    Value = 1500m,
                    Recipient = new Recipient
                    {
                        Name = "John Doe",
                        Address = null
                    }
                }
            }
        };

        var containers = new List<Container>
        {
            new Container
            {
                Id = 1,
                ContainerId = "CONTAINER_001"
            }
        };

        _processingResultRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(pendingResults);

        _containerRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<Container, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(containers);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().HaveCount(1);

        var approval = result.Data.First();
        approval.RecipientName.Should().Be("John Doe");
        approval.Address.Should().Be("Address not available");
        approval.Weight.Should().Be(15.0m);
        approval.Value.Should().Be(1500m);
    }

    [Fact]
    public async Task Handle_WithUnknownContainer_ShouldUseUnknownContainerId()
    {
        // Arrange
        var query = new GetPendingApprovalsQuery();

        var pendingResults = new List<ParcelProcessingResult>
        {
            new ParcelProcessingResult
            {
                Id = 1,
                ParcelId = 1,
                ContainerId = 999, // Non-existent container
                Status = "PendingForApproval",
                AssignedDepartment = "Heavy",
                ProcessingNotes = "High-value parcel requires approval",
                ProcessedAt = DateTime.UtcNow.AddHours(-1),
                Parcel = new Parcel
                {
                    Id = 1,
                    Weight = 15.0m,
                    Value = 1500m,
                    Recipient = new Recipient { Name = "John Doe" }
                }
            }
        };

        var containers = new List<Container>(); // Empty container list

        _processingResultRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(pendingResults);

        _containerRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(containers);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Should().HaveCount(1);

        var approval = result.Data.First();
        approval.ContainerIdString.Should().Be("Unknown");
    }

    [Fact]
    public async Task Handle_WithRepositoryException_ShouldReturnFailedResponse()
    {
        // Arrange
        var query = new GetPendingApprovalsQuery();

        _processingResultRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().NotBeNull();
        result.Data.Should().BeEmpty();
        result.Message.Should().Be("Failed to retrieve pending approvals");
        result.Error.Should().NotBeNull();

        await _containerRepository.DidNotReceive().GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<Container, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<System.Func<Container, object>>[]>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithContainerRepositoryException_ShouldReturnFailedResponse()
    {
        // Arrange
        var query = new GetPendingApprovalsQuery();

        var pendingResults = new List<ParcelProcessingResult>
        {
            new ParcelProcessingResult
            {
                Id = 1,
                ParcelId = 1,
                ContainerId = 1,
                Status = "PendingForApproval",
                AssignedDepartment = "Heavy",
                ProcessingNotes = "High-value parcel requires approval",
                ProcessedAt = DateTime.UtcNow.AddHours(-1),
                Parcel = new Parcel
                {
                    Id = 1,
                    Weight = 15.0m,
                    Value = 1500m,
                    Recipient = new Recipient { Name = "John Doe" }
                }
            }
        };

        _processingResultRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<System.Func<ParcelProcessingResult, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<ParcelProcessingResult, object>>[]>(),
            Arg.Any<CancellationToken>())
            .Returns(pendingResults);

        _containerRepository.GetAllAsync(
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, bool>>>(),
            Arg.Any<System.Linq.Expressions.Expression<Func<Container, object>>[]>(),
            Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Container repository failed"));

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().NotBeNull();
        result.Data.Should().BeEmpty();
        result.Message.Should().Be("Failed to retrieve pending approvals");
        result.Error.Should().NotBeNull();
    }
}
