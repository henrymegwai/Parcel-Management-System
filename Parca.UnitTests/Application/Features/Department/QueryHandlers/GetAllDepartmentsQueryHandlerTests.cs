using FluentAssertions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Parca.Application.Features.Department.QueryHandlers;
using Parca.Application.Features.Department.Queries;
using Parca.Domain.Entities;
using Parca.Persistence.Repositories;
using Parca.UnitTests.TestData;
using Xunit;

namespace Parca.UnitTests.Application.Features.Department.QueryHandlers;

public class GetAllDepartmentsQueryHandlerTests
{
    private readonly IRepository<Domain.Entities.Department> _departmentRepository;
    private readonly GetAllDepartmentsQueryHandler _sut;

    public GetAllDepartmentsQueryHandlerTests()
    {
        _departmentRepository = Substitute.For<IRepository<Domain.Entities.Department>>();
        _sut = new GetAllDepartmentsQueryHandler(_departmentRepository);
    }

    [Fact]
    public async Task Handle_WithDepartments_ShouldReturnDepartmentSummary()
    {
        // Arrange
        var departments = DepartmentTestDataFactory.CreateSampleDepartments();

        _departmentRepository.GetAllAsync(null, Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, object>>[]>(), Arg.Any<CancellationToken>()).Returns(departments);

        var query = new GetAllDepartmentsQuery();

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.TotalDepartments.Should().Be(3);
        result.Data.ActiveDepartments.Should().Be(2);
        result.Data.InactiveDepartments.Should().Be(1);
        result.Data.Departments.Should().HaveCount(3);
        
        result.Data.Departments[0].Name.Should().Be("Mail Department");
        result.Data.Departments[0].IsActive.Should().BeTrue();
        result.Data.Departments[0].ProcessingRuleName.Should().Be("Default Rule");
        
        result.Data.Departments[1].Name.Should().Be("Regular Department");
        result.Data.Departments[1].IsActive.Should().BeTrue();
        
        result.Data.Departments[2].Name.Should().Be("Heavy Department");
        result.Data.Departments[2].IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_WithNoDepartments_ShouldReturnEmptySummary()
    {
        // Arrange
        _departmentRepository.GetAllAsync(null,
                Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, object>>[]>(),
                Arg.Any<CancellationToken>())
            .Returns(new List<Domain.Entities.Department>());

        var query = new GetAllDepartmentsQuery();

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.TotalDepartments.Should().Be(0);
        result.Data.ActiveDepartments.Should().Be(0);
        result.Data.InactiveDepartments.Should().Be(0);
        result.Data.Departments.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithAllActiveDepartments_ShouldReturnCorrectCounts()
    {
        // Arrange
        var departments = DepartmentTestDataFactory.CreateAllActiveDepartments();

        _departmentRepository.GetAllAsync(null, Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, object>>[]>(), Arg.Any<CancellationToken>()).Returns(departments);

        var query = new GetAllDepartmentsQuery();

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.TotalDepartments.Should().Be(2);
        result.Data.ActiveDepartments.Should().Be(2);
        result.Data.InactiveDepartments.Should().Be(0);
        result.Data.Departments.Should().HaveCount(2);
        result.Data.Departments.Should().OnlyContain(d => d.IsActive);
    }

    [Fact]
    public async Task Handle_WithAllInactiveDepartments_ShouldReturnCorrectCounts()
    {
        // Arrange
        var departments = DepartmentTestDataFactory.CreateAllInactiveDepartments();

        _departmentRepository.GetAllAsync(null, Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, object>>[]>(), Arg.Any<CancellationToken>()).Returns(departments);

        var query = new GetAllDepartmentsQuery();

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.TotalDepartments.Should().Be(2);
        result.Data.ActiveDepartments.Should().Be(0);
        result.Data.InactiveDepartments.Should().Be(2);
        result.Data.Departments.Should().HaveCount(2);
        result.Data.Departments.Should().OnlyContain(d => !d.IsActive);
    }

    [Fact]
    public async Task Handle_WithNullProcessingRule_ShouldHandleGracefully()
    {
        // Arrange
        var departments = new List<Domain.Entities.Department>
        {
            new()
            {
                Id = 1,
                Name = "Department 1",
                IsActive = true,
                ProcessingRule = null!
            }
        };

        _departmentRepository.GetAllAsync(null,
                Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, object>>[]>(),
                Arg.Any<CancellationToken>())
            .Returns(departments);

        var query = new GetAllDepartmentsQuery();

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.Departments.Should().HaveCount(1);
        result.Data.Departments[0].ProcessingRuleName.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithRepositoryException_ShouldPropagateException()
    {
        // Arrange
        _departmentRepository.GetAllAsync(null, Arg.Any<System.Linq.Expressions.Expression<Func<Domain.Entities.Department, object>>[]>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("Database connection failed"));

        var query = new GetAllDepartmentsQuery();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _sut.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithLargeNumberOfDepartments_ShouldHandleCorrectly()
    {
        // Arrange
        var departments = Enumerable.Range(1, 100).Select(i => new Domain.Entities.Department
        {
            Id = i,
            Name = $"Department {i}",
            IsActive = i % 2 == 0, // Even numbers are active
            ProcessingRule = new ProcessingRule { Name = $"Rule {i}" }
        }).ToList();

        _departmentRepository.GetAllAsync(null, Arg.Any<System.Linq.Expressions.Expression<System.Func<Domain.Entities.Department, object>>[]>(), Arg.Any<CancellationToken>()).Returns(departments);

        var query = new GetAllDepartmentsQuery();

        // Act
        var result = await _sut.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data.TotalDepartments.Should().Be(100);
        result.Data.ActiveDepartments.Should().Be(50);
        result.Data.InactiveDepartments.Should().Be(50);
        result.Data.Departments.Should().HaveCount(100);
    }
}
