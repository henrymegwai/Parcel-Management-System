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
using Xunit;

namespace Parca.UnitTests.Application.Features.Department.CommandHandlers;

public class UpdateDepartmentCommandHandlerTests
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateDepartmentCommand> _validator;
    private readonly UpdateDepartmentCommandHandler _sut;

    public UpdateDepartmentCommandHandlerTests()
    {
        _departmentRepository = Substitute.For<IRepository<Domain.Entities.Department>>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        var logger = Substitute.For<ILogger<UpdateDepartmentCommandHandler>>();
        _validator = Substitute.For<IValidator<UpdateDepartmentCommand>>();
        _sut = new UpdateDepartmentCommandHandler(_validator, logger, _departmentRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldUpdateDepartmentSuccessfully()
    {
        // Arrange
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            Name = "Updated Department",
            MinWeight = 5,
            MaxWeight = 15,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Old Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);
        
        _departmentRepository.FirstOrDefaultAsync(
                Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, bool>>>(),
                Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null);
        
        _departmentRepository.UpdateAsync(Arg.Any<Domain.Entities.Department>()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Name.Should().Be("Updated Department");
        result.Data.MinWeight.Should().Be(5);
        result.Data.MaxWeight.Should().Be(15);

        await _departmentRepository.Received(1).UpdateAsync(Arg.Any<Domain.Entities.Department>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithNonExistentDepartment_ShouldReturnFailureResponse()
    {
        // Arrange
        var command = new UpdateDepartmentCommand
        {
            Id = 999,
            Name = "Updated Department",
            MinWeight = 5,
            MaxWeight = 15,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns((Domain.Entities.Department?)null);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Message.Should().Contain("Department with id '999' not found");
        result.Data.Should().BeNull();

        await _departmentRepository.DidNotReceive().UpdateAsync(Arg.Any<Domain.Entities.Department>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithDuplicateName_ShouldReturnFailureResponse()
    {
        // Arrange
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            Name = "Existing Department",
            MinWeight = 5,
            MaxWeight = 15,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Old Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var duplicateDepartment = new Domain.Entities.Department
        {
            Id = 2,
            Name = "Existing Department",
            MinWeight = 0,
            MaxWeight = 5,
            ProcessingRuleId = 1,
            IsActive = true
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);
        
        _departmentRepository.FirstOrDefaultAsync(
                Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, bool>>>(),
                Arg.Any<CancellationToken>())
            .Returns(duplicateDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Message.Should().Contain("Department with name 'Existing Department' already exists");
        result.Data.Should().BeNull();

        await _departmentRepository.DidNotReceive().UpdateAsync(Arg.Any<Domain.Entities.Department>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithOverlappingWeightRange_ShouldReturnFailureResponse()
    {
        // Arrange
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            Name = "Updated Department",
            MinWeight = 2,
            MaxWeight = 8,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Old Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var overlappingDepartment = new Domain.Entities.Department
        {
            Id = 2,
            Name = "Other Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);
        
        _departmentRepository.FirstOrDefaultAsync(
                Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, bool>>>(),
                Arg.Any<CancellationToken>())
            .Returns(null, overlappingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Message.Should().Contain("Department weight range overlaps with existing departments");
        result.Data.Should().BeNull();

        await _departmentRepository.DidNotReceive().UpdateAsync(Arg.Any<Domain.Entities.Department>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithValidationFailure_ShouldReturnValidationError()
    {
        // Arrange
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            Name = "",
            MinWeight = -1,
            MaxWeight = 15,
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
        result.Message.Should().Contain("Validation Failed");
        result.Data.Should().BeNull();

        await _departmentRepository.DidNotReceive().UpdateAsync(Arg.Any<Domain.Entities.Department>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithSameNameAsSelf_ShouldUpdateSuccessfully()
    {
        // Arrange
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            Name = "Same Name",
            MinWeight = 5,
            MaxWeight = 15,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Same Name",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);
        _departmentRepository.FirstOrDefaultAsync(Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, bool>>>(), Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null);
        _departmentRepository.UpdateAsync(Arg.Any<Domain.Entities.Department>()).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Name.Should().Be("Same Name");

        await _departmentRepository.Received(1).UpdateAsync(Arg.Any<Domain.Entities.Department>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithRepositoryException_ShouldPropagateException()
    {
        // Arrange
        var command = new UpdateDepartmentCommand
        {
            Id = 1,
            Name = "Updated Department",
            MinWeight = 5,
            MaxWeight = 15,
            ProcessingRuleId = 1,
            IsActive = true
        };

        var validationResult = new ValidationResult();
        _validator.ValidateAsync(command, Arg.Any<CancellationToken>()).Returns(validationResult);

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Old Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);
        _departmentRepository.FirstOrDefaultAsync(Arg.Any<System.Linq.Expressions.Expression<System.Func<Domain.Entities.Department, bool>>>(), Arg.Any<CancellationToken>())
            .Returns((Domain.Entities.Department?)null);
        _departmentRepository.UpdateAsync(Arg.Any<Domain.Entities.Department>())
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _sut.Handle(command, CancellationToken.None));
    }
}
