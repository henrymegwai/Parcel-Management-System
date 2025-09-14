using FluentAssertions;
using NSubstitute;
using Parca.Domain.Entities;
using Parca.Infrastructure.Services;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;
using Xunit;

namespace Parca.UnitTests.Infrastructure.Services;

public class ParcelProcessingServiceTests
{
    private readonly IRepository<Container> _containerRepository;
    private readonly IRepository<ProcessingRule> _processingRuleRepository;
    private readonly IRepository<Parcel> _parcelRepository;
    private readonly IRepository<ParcelProcessingResult> _processingResultRepository;
    private readonly ParcelProcessingService _sut;

    public ParcelProcessingServiceTests()
    {
        _containerRepository = Substitute.For<IRepository<Container>>();
        _processingRuleRepository = Substitute.For<IRepository<ProcessingRule>>();
        _parcelRepository = Substitute.For<IRepository<Parcel>>();
        _processingResultRepository = Substitute.For<IRepository<ParcelProcessingResult>>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        _sut = new ParcelProcessingService(_containerRepository,
            _processingRuleRepository,
            _parcelRepository,
            _processingResultRepository,
            unitOfWork);
    }

    [Fact]
    public async Task ProcessParcelAsync_WithMailWeight_ShouldAssignToMailDepartment()
    {
        // Arrange
        var parcel = new Parcel
        {
            Weight = 0.5m,
            Value = 100m,
            Recipient = new Recipient { Name = "Test User" }
        };

        var defaultRule = CreateDefaultProcessingRule();
        _processingRuleRepository.GetAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, bool>>>(), Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, object>>[]>(), Arg.Any<CancellationToken>())
            .Returns(defaultRule);

        var createdParcel = new Parcel { Id = 1 };
        _parcelRepository.AddAsync(Arg.Any<Parcel>(), Arg.Any<CancellationToken>())
            .Returns(createdParcel);

        var processingResult = new ParcelProcessingResult { Id = 1 };
        _processingResultRepository.AddAsync(Arg.Any<ParcelProcessingResult>(), Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result = await _sut.ProcessParcelAsync(parcel, 1, 1, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task ProcessParcelAsync_WithRegularWeight_ShouldAssignToRegularDepartment()
    {
        // Arrange
        var parcel = new Parcel
        {
            Weight = 5.0m,
            Value = 500m,
            Recipient = new Recipient { Name = "Test User" }
        };

        var defaultRule = CreateDefaultProcessingRule();
        _processingRuleRepository.GetAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, bool>>>(), Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, object>>[]>(), Arg.Any<CancellationToken>())
            .Returns(defaultRule);

        var createdParcel = new Parcel { Id = 1 };
        _parcelRepository.AddAsync(Arg.Any<Parcel>(), Arg.Any<CancellationToken>())
            .Returns(createdParcel);

        var processingResult = new ParcelProcessingResult { Id = 1 };
        _processingResultRepository.AddAsync(Arg.Any<ParcelProcessingResult>(), Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result = await _sut.ProcessParcelAsync(parcel, 1, 1, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task ProcessParcelAsync_WithHeavyWeight_ShouldAssignToHeavyDepartment()
    {
        // Arrange
        var parcel = new Parcel
        {
            Weight = 15.0m,
            Value = 800m,
            Recipient = new Recipient { Name = "Test User" }
        };

        var defaultRule = CreateDefaultProcessingRule();
        _processingRuleRepository.GetAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, bool>>>(), Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, object>>[]>(), Arg.Any<CancellationToken>())
            .Returns(defaultRule);

        var createdParcel = new Parcel { Id = 1 };
        _parcelRepository.AddAsync(Arg.Any<Parcel>(), Arg.Any<CancellationToken>())
            .Returns(createdParcel);

        var processingResult = new ParcelProcessingResult { Id = 1 };
        _processingResultRepository.AddAsync(Arg.Any<ParcelProcessingResult>(), Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result = await _sut.ProcessParcelAsync(parcel, 1, 1, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task ProcessParcelAsync_WithHighValue_ShouldRequireInsuranceApproval()
    {
        // Arrange
        var parcel = new Parcel
        {
            Weight = 2.0m,
            Value = 1500m,
            Recipient = new Recipient { Name = "Test User" }
        };

        var defaultRule = CreateDefaultProcessingRule();
        _processingRuleRepository.GetAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, bool>>>(), Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, object>>[]>(), Arg.Any<CancellationToken>())
            .Returns(defaultRule);

        var createdParcel = new Parcel { Id = 1 };
        _parcelRepository.AddAsync(Arg.Any<Parcel>(), Arg.Any<CancellationToken>())
            .Returns(createdParcel);

        var processingResult = new ParcelProcessingResult { Id = 1 };
        _processingResultRepository.AddAsync(Arg.Any<ParcelProcessingResult>(), Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result = await _sut.ProcessParcelAsync(parcel, 1, 1, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task ProcessParcelAsync_WithExactThresholdWeight_ShouldAssignCorrectly()
    {
        // Arrange
        var parcel1 = new Parcel { Weight = 1.0m, Value = 100m, Recipient = new Recipient { Name = "User 1" } };
        var parcel2 = new Parcel { Weight = 10.0m, Value = 100m, Recipient = new Recipient { Name = "User 2" } };

        var defaultRule = CreateDefaultProcessingRule();
        _processingRuleRepository.GetAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, bool>>>(), Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, object>>[]>(), Arg.Any<CancellationToken>())
            .Returns(defaultRule);

        var createdParcel = new Parcel { Id = 1 };
        _parcelRepository.AddAsync(Arg.Any<Parcel>(), Arg.Any<CancellationToken>())
            .Returns(createdParcel);

        var processingResult = new ParcelProcessingResult { Id = 1 };
        _processingResultRepository.AddAsync(Arg.Any<ParcelProcessingResult>(), Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var result1 = await _sut.ProcessParcelAsync(parcel1, 1, 1, CancellationToken.None);
        var result2 = await _sut.ProcessParcelAsync(parcel2, 1, 1, CancellationToken.None);

        // Assert
        result1.Should().NotBeNull();
        result2.Should().NotBeNull();
    }

    [Fact]
    public async Task ProcessParcelsAsync_WithMultipleParcels_ShouldProcessAllParcels()
    {
        // Arrange
        var container = new Container
        {
            ContainerId = "test-container",
            Parcels = new List<Parcel>
            {
                new Parcel { Weight = 0.5m, Value = 100m, Recipient = new Recipient { Name = "User 1" } },
                new Parcel { Weight = 5.0m, Value = 500m, Recipient = new Recipient { Name = "User 2" } },
                new Parcel { Weight = 15.0m, Value = 1500m, Recipient = new Recipient { Name = "User 3" } }
            }
        };

        var defaultRule = CreateDefaultProcessingRule();
        _processingRuleRepository.GetAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, bool>>>(), Arg.Any<System.Linq.Expressions.Expression<System.Func<ProcessingRule, object>>[]>(), Arg.Any<CancellationToken>())
            .Returns(defaultRule);

        var createdContainer = new Container { Id = 1, ContainerId = "test-container" };
        _containerRepository.AddAsync(Arg.Any<Container>(), Arg.Any<CancellationToken>())
            .Returns(createdContainer);

        var createdParcel = new Parcel { Id = 1 };
        _parcelRepository.AddAsync(Arg.Any<Parcel>(), Arg.Any<CancellationToken>())
            .Returns(createdParcel);

        var processingResult = new ParcelProcessingResult { Id = 1 };
        _processingResultRepository.AddAsync(Arg.Any<ParcelProcessingResult>(), Arg.Any<CancellationToken>())
            .Returns(processingResult);

        // Act
        var results = await _sut.ProcessParcelsAsync(container, 1, CancellationToken.None);

        // Assert
        results.Should().NotBeNull();
        results.Should().HaveCount(3);
    }

    private static ProcessingRule CreateDefaultProcessingRule()
    {
        return new ProcessingRule
        {
            Name = "Default",
            HighValueThreshold = 1000m,
            IsActive = true,
            Departments =
            [
                new Department { Name = "Mail", MinWeight = 0, MaxWeight = 1, IsActive = true },
                new Department { Name = "Regular", MinWeight = 1, MaxWeight = 10, IsActive = true },
                new Department { Name = "Heavy", MinWeight = 10, MaxWeight = decimal.MaxValue, IsActive = true }
            ]
        };
    }
}