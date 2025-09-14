using FluentAssertions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Features.Department.QueryHandlers;
using Parca.Application.Features.Department.Queries;
using Parca.Domain.Entities;
using Parca.Persistence.Repositories;
using Xunit;

namespace Parca.UnitTests.Application.Features.Department.QueryHandlers;

public class GetDepartmentByIdQueryHandlerTests
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;
    private readonly GetDepartmentByIdQueryHandler _sut;

    public GetDepartmentByIdQueryHandlerTests()
    {
        _departmentRepository = Substitute.For<IRepository<Domain.Entities.Department>>();
        _sut = new GetDepartmentByIdQueryHandler(_departmentRepository);
    }

    [Fact]
    public async Task Handle_WithExistingDepartment_ShouldReturnDepartment()
    {
        // Arrange
        var query = new GetDepartmentByIdQuery { Id = 1 };

        var department = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true,
            ProcessingRule = new ProcessingRule { Name = "Default Rule" },
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow
        };

        _departmentRepository.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns(department);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(1);
        result.Data.Name.Should().Be("Test Department");
        result.Data.MinWeight.Should().Be(0);
        result.Data.MaxWeight.Should().Be(10);
        result.Data.ProcessingRuleId.Should().Be(1);
        result.Data.IsActive.Should().BeTrue();
        result.Data.ProcessingRuleName.Should().Be("Default Rule");
        result.Data.CreatedAt.Should().Be(department.CreatedAt);
        result.Data.UpdatedAt.Should().Be(department.UpdatedAt);
    }

    [Fact]
    public async Task Handle_WithNonExistentDepartment_ShouldReturnFailureResponse()
    {
        // Arrange
        var query = new GetDepartmentByIdQuery { Id = 999 };

        _departmentRepository.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns((Domain.Entities.Department?)null);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeNull();
        result.Message.Should().Contain("Department with Id 999 not found");
    }

    [Fact]
    public async Task Handle_WithInactiveDepartment_ShouldReturnDepartment()
    {
        // Arrange
        var query = new GetDepartmentByIdQuery { Id = 1 };

        var department = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Inactive Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = false,
            ProcessingRule = new ProcessingRule { Name = "Default Rule" }
        };

        _departmentRepository.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns(department);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(1);
        result.Data.Name.Should().Be("Inactive Department");
        result.Data.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WithNullProcessingRule_ShouldHandleGracefully()
    {
        // Arrange
        var query = new GetDepartmentByIdQuery { Id = 1 };

        var department = new Domain.Entities.Department
        {
            Id = 1,
            Name = "Test Department",
            MinWeight = 0,
            MaxWeight = 10,
            ProcessingRuleId = 1,
            IsActive = true,
            ProcessingRule = null!
        };

        _departmentRepository.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns(department);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be(1);
        result.Data.ProcessingRuleName.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithRepositoryException_ShouldPropagateException()
    {
        // Arrange
        var query = new GetDepartmentByIdQuery { Id = 1 };

        _departmentRepository.GetByIdAsync(query.Id, Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _sut.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithZeroId_ShouldReturnFailureResponse()
    {
        // Arrange
        var query = new GetDepartmentByIdQuery { Id = 0 };

        _departmentRepository.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns((Domain.Entities.Department?)null);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeNull();
        result.Message.Should().Contain("Department with Id 0 not found");
    }

    [Fact]
    public async Task Handle_WithNegativeId_ShouldReturnFailureResponse()
    {
        // Arrange
        var query = new GetDepartmentByIdQuery { Id = -1 };

        _departmentRepository.GetByIdAsync(query.Id, Arg.Any<CancellationToken>()).Returns((Domain.Entities.Department?)null);

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeFalse();
        result.Data.Should().BeNull();
        result.Message.Should().Contain("Department with Id -1 not found");
    }
}
