using FluentAssertions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Features.Department.CommandHandlers;
using Parca.Application.Features.Department.Commands;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;
using Xunit;

namespace Parca.UnitTests.Application.Features.Department.CommandHandlers;

public class DeleteDepartmentCommandHandlerTests
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;
    private readonly DeleteDepartmentCommandHandler _sut;

    public DeleteDepartmentCommandHandlerTests()
    {
        _departmentRepository = Substitute.For<IRepository<Domain.Entities.Department>>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        _sut = new DeleteDepartmentCommandHandler(_departmentRepository, unitOfWork);
    }

    [Fact]
    public async Task Handle_WithExistingDepartment_ShouldDeleteSuccessfully()
    {
        // Arrange
        var command = new DeleteDepartmentCommand { Id = 1 };

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().BeTrue();
        result.Data.Should().Be("Department deleted successfully");
        await _departmentRepository.Received(1).RemoveAsync(existingDepartment);
    }

    [Fact]
    public async Task Handle_WithNonExistentDepartment_ShouldReturnFalse()
    {
        // Arrange
        var command = new DeleteDepartmentCommand { Id = 999 };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns((Domain.Entities.Department?)null);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().BeFalse();
        result.Data.Should().Be("Department with id 999 not found");
        await _departmentRepository.DidNotReceive().RemoveAsync(Arg.Any<Domain.Entities.Department>());
    }

    [Fact]
    public async Task Handle_WithRepositoryException_ShouldPropagateException()
    {
        // Arrange
        var command = new DeleteDepartmentCommand { Id = 1 };

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);
        _departmentRepository.RemoveAsync(existingDepartment).ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _sut.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithInactiveDepartment_ShouldDeleteSuccessfully()
    {
        // Arrange
        var command = new DeleteDepartmentCommand { Id = 1 };

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Inactive Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = false
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().BeTrue();
        result.Data.Should().Be("Department deleted successfully");
        await _departmentRepository.Received(1).RemoveAsync(existingDepartment);
    }
}
