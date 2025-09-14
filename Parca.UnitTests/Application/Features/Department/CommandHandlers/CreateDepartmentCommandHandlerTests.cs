using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Features.Department.CommandHandlers;
using Parca.Application.Features.Department.Commands;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;
using Parca.UnitTests.TestData;
using Xunit;

namespace Parca.UnitTests.Application.Features.Department.CommandHandlers;

public class CreateDepartmentCommandHandlerTests
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateDepartmentCommand> _validator;
    private readonly CreateDepartmentCommandHandler _sut;

    public CreateDepartmentCommandHandlerTests()
    {
        _departmentRepository = Substitute.For<IRepository<Domain.Entities.Department>>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _validator = Substitute.For<IValidator<CreateDepartmentCommand>>();
        var logger = Substitute.For<ILogger<CreateDepartmentCommandHandler>>();
        _sut = new CreateDepartmentCommandHandler(_departmentRepository, _unitOfWork, _validator, logger);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldCreateDepartmentSuccessfully()
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var createdDepartment = DepartmentTestDataFactory.CreateSingleDepartment(
            id: 1,
            name: "Test Department",
            minWeight: 0,
            maxWeight: 10,
            processingRuleId: 1,
            isActive: true);

        _departmentRepository.FirstOrDefaultAsync(
                Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, bool>>>(),
                Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null);
        _departmentRepository.AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>())
            .Returns(createdDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Name.Should().Be("Test Department");
        result.Data.MinWeight.Should().Be(0);
        result.Data.MaxWeight.Should().Be(10);
        result.Data.ProcessingRuleId.Should().Be(1);
        result.Data.IsActive.Should().BeTrue();

        await _departmentRepository.Received(1).AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WithDuplicateName_ShouldReturnFailureResponse()
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Name = "Existing Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var existingDepartment = DepartmentTestDataFactory.CreateDuplicateNameDepartment(
            id: 1,
            name: "Existing Department",
            minWeight: 0,
            maxWeight: 5,
            processingRuleId: 1,
            isActive: true);

        _departmentRepository.FirstOrDefaultAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<Domain.Entities.Department, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(existingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Message.Should().Contain("Department with name 'Existing Department' already exists");
        result.Data.Should().NotBeNull();
        result.Data.Name.Should().Be("Existing Department");

        await _departmentRepository.DidNotReceive().AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WithOverlappingWeightRange_ShouldReturnFailureResponse()
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Name = "New Department",
            MinWeight = 2,
            MaxWeight = 8,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var overlappingDepartment = DepartmentTestDataFactory.CreateOverlappingDepartment(
            id: 1,
            name: "Existing Department",
            minWeight: 0,
            maxWeight: 10,
            processingRuleId: 1,
            isActive: true);

        // Mock the repository calls to return different results for different queries
        _departmentRepository.FirstOrDefaultAsync(
                Arg.Any<System.Linq.Expressions.Expression<System.Func<Domain.Entities.Department, bool>>>(),
                Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null, overlappingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Message.Should().Contain("Department weight range overlaps with existing department");
        result.Data.Should().NotBeNull();

        await _departmentRepository.DidNotReceive().AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WithValidationFailure_ShouldReturnValidationError()
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Name = "",
            MinWeight = -1,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationErrors = new[]
        {
            new ValidationFailure("Name", "Name is required"),
            new ValidationFailure("MinWeight", "MinWeight must be greater than 0")
        };
        var validationResult = new ValidationResult(validationErrors);
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Message.Should().Be("Validation Failed");
        result.Data.Should().BeNull();
        result.Error.Should().NotBeNull();
        validationResult.Errors.Should().HaveCount(2);

        await _departmentRepository.DidNotReceive().AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WithRepositoryException_ShouldPropagateException()
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        _departmentRepository.FirstOrDefaultAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<Domain.Entities.Department, bool>>>(), Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null);
        _departmentRepository.AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _sut.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task HandleAsync_WithInactiveDepartment_ShouldNotCheckForOverlaps()
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Name = "New Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = false
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var createdDepartment = DepartmentTestDataFactory.CreateSingleDepartment(
            id: 1,
            name: "New Department",
            minWeight: 0,
            maxWeight: 10,
            processingRuleId: 1,
            isActive: false);

        _departmentRepository.FirstOrDefaultAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<Domain.Entities.Department, bool>>>(), Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null);
        _departmentRepository.AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>())
            .Returns(createdDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.IsActive.Should().BeFalse();

        await _departmentRepository.Received(1).AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WithExactWeightBoundaries_ShouldCreateSuccessfully()
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Name = "Boundary Department",
            MinWeight = 10,
            MaxWeight = 20,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var createdDepartment = DepartmentTestDataFactory.CreateSingleDepartment(
            id: 1,
            name: "Boundary Department",
            minWeight: 10,
            maxWeight: 20,
            processingRuleId: 1,
            isActive: true);

        _departmentRepository.FirstOrDefaultAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<Domain.Entities.Department, bool>>>(), Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null);
        _departmentRepository.AddAsync(Arg.Any<Domain.Entities.Department>(), Arg.Any<CancellationToken>())
            .Returns(createdDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.MinWeight.Should().Be(10);
        result.Data.MaxWeight.Should().Be(20);
    }
}
