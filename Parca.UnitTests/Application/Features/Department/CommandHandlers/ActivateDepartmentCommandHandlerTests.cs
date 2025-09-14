using FluentAssertions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Features.Department.CommandHandlers;
using Parca.Application.Features.Department.Commands;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;
using Xunit;

namespace Parca.UnitTests.Application.Features.Department.CommandHandlers;

public class ActivateDepartmentCommandHandlerTests
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;
    private readonly ActivateDepartmentCommandHandler _sut;

    public ActivateDepartmentCommandHandlerTests()
    {
        _departmentRepository = Substitute.For<IRepository<Domain.Entities.Department>>();
        var unitOfWork = Substitute.For<IUnitOfWork>();
        _sut = new ActivateDepartmentCommandHandler(_departmentRepository, unitOfWork);
    }

    [Fact]
    public async Task Handle_WithInactiveDepartment_ShouldActivateSuccessfully()
    {
        // Arrange
        var command = new ActivateDepartmentCommand { Id = 1 };

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = false,
            UpdatedAt = null
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().BeTrue();
        result.Data.Should().Be("Department activated successfully");
        existingDepartment.IsActive.Should().BeTrue();
        existingDepartment.UpdatedAt.Should().NotBeNull();
        await _departmentRepository.Received(1).UpdateAsync(existingDepartment);
    }

    [Fact]
    public async Task Handle_WithAlreadyActiveDepartment_ShouldReturnTrue()
    {
        // Arrange
        var command = new ActivateDepartmentCommand { Id = 1 };

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true,
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().BeTrue();
        result.Data.Should().Be("Department activated successfully");
        existingDepartment.IsActive.Should().BeTrue();
        await _departmentRepository.Received(1).UpdateAsync(existingDepartment);
    }

    [Fact]
    public async Task Handle_WithNonExistentDepartment_ShouldReturnFalse()
    {
        // Arrange
        var command = new ActivateDepartmentCommand { Id = 999 };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns((Domain.Entities.Department?)null);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().BeFalse();
        await _departmentRepository.DidNotReceive().UpdateAsync(Arg.Any<Domain.Entities.Department>());
    }

    [Fact]
    public async Task Handle_WithRepositoryException_ShouldPropagateException()
    {
        // Arrange
        var command = new ActivateDepartmentCommand { Id = 1 };

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = false
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);
        _departmentRepository.UpdateAsync(existingDepartment).ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _sut.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithNullUpdatedAt_ShouldSetUpdatedAt()
    {
        // Arrange
        var command = new ActivateDepartmentCommand { Id = 1 };

        var existingDepartment = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = false,
            UpdatedAt = null
        };

        _departmentRepository.GetByIdAsync(command.Id, Arg.Any<CancellationToken>()).Returns(existingDepartment);

        // Act
        var result = await _sut.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().BeTrue();
        existingDepartment.UpdatedAt.Should().NotBeNull();
        existingDepartment.UpdatedAt.Should().BeCloseTo(System.DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }
}
