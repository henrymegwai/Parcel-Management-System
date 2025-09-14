using Parca.Domain.Entities;

namespace Parca.UnitTests.TestData;

public static class DepartmentTestDataFactory
{
    public static List<Domain.Entities.Department> CreateSampleDepartments()
    {
        return new List<Domain.Entities.Department>
        {
            new Domain.Entities.Department
            {
                Id = 1,
                Name = "Mail Department",
                MinWeight = 0,
                MaxWeight = 1,
                IsActive = true,
                ProcessingRule = new ProcessingRule { Name = "Default Rule" },
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow
            },
            new Domain.Entities.Department
            {
                Id = 2,
                Name = "Regular Department",
                MinWeight = 1,
                MaxWeight = 10,
                IsActive = true,
                ProcessingRule = new ProcessingRule { Name = "Default Rule" },
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow
            },
            new Domain.Entities.Department
            {
                Id = 3,
                Name = "Heavy Department",
                MinWeight = 10,
                MaxWeight = 100,
                IsActive = false,
                ProcessingRule = new ProcessingRule { Name = "Default Rule" },
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow
            }
        };
    }

    public static List<Domain.Entities.Department> CreateAllActiveDepartments()
    {
        return new List<Domain.Entities.Department>
        {
            new Domain.Entities.Department
            {
                Id = 1,
                Name = "Department 1",
                MinWeight = 0,
                MaxWeight = 5,
                IsActive = true,
                ProcessingRule = new ProcessingRule { Name = "Rule 1" },
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow
            },
            new Domain.Entities.Department
            {
                Id = 2,
                Name = "Department 2",
                MinWeight = 5,
                MaxWeight = 10,
                IsActive = true,
                ProcessingRule = new ProcessingRule { Name = "Rule 2" },
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow
            }
        };
    }

    public static List<Domain.Entities.Department> CreateAllInactiveDepartments()
    {
        return new List<Domain.Entities.Department>
        {
            new Domain.Entities.Department
            {
                Id = 1,
                Name = "Department 1",
                MinWeight = 0,
                MaxWeight = 5,
                IsActive = false,
                ProcessingRule = new ProcessingRule { Name = "Rule 1" },
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow
            },
            new Domain.Entities.Department
            {
                Id = 2,
                Name = "Department 2",
                MinWeight = 5,
                MaxWeight = 10,
                IsActive = false,
                ProcessingRule = new ProcessingRule { Name = "Rule 2" },
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow
            }
        };
    }

    public static List<Domain.Entities.Department> CreateDepartmentsWithNullProcessingRule()
    {
        return new List<Domain.Entities.Department>
        {
            new Domain.Entities.Department
            {
                Id = 1,
                Name = "Department 1",
                MinWeight = 0,
                MaxWeight = 5,
                IsActive = true,
                ProcessingRule = null!,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow
            }
        };
    }

    public static List<Domain.Entities.Department> CreateLargeNumberOfDepartments(int count = 100)
    {
        return Enumerable.Range(1, count).Select(i => new Department
        {
            Id = i,
            Name = $"Department {i}",
            MinWeight = (i - 1) * 5,
            MaxWeight = i * 5,
            IsActive = i % 2 == 0, // Even numbers are active
            ProcessingRule = new ProcessingRule { Name = $"Rule {i}" },
            CreatedAt = DateTime.UtcNow.AddDays(-i),
            UpdatedAt = DateTime.UtcNow
        }).ToList();
    }

    public static Domain.Entities.Department CreateSingleDepartment(
        int id = 1,
        string name = "Test Department",
        decimal minWeight = 0,
        decimal maxWeight = 10,
        int processingRuleId = 1,
        bool isActive = true,
        string processingRuleName = "Default Rule",
        ProcessingRule? processingRule = null)
    {
        return new Domain.Entities.Department
        {
            Id = id,
            Name = name,
            MinWeight = minWeight,
            MaxWeight = maxWeight,
            ProcessingRuleId = processingRuleId,
            IsActive = isActive,
            ProcessingRule = processingRule ?? new ProcessingRule { Name = processingRuleName },
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow
        };
    }

    public static Domain.Entities.Department CreateOverlappingDepartment(
        int id = 2,
        string name = "Overlapping Department",
        decimal minWeight = 0,
        decimal maxWeight = 10,
        int processingRuleId = 1,
        bool isActive = true)
    {
        return CreateSingleDepartment(id, name, minWeight, maxWeight, processingRuleId, isActive);
    }

    public static Domain.Entities.Department CreateDuplicateNameDepartment(
        int id = 2,
        string name = "Existing Department",
        decimal minWeight = 0,
        decimal maxWeight = 5,
        int processingRuleId = 1,
        bool isActive = true)
    {
        return CreateSingleDepartment(id, name, minWeight, maxWeight, processingRuleId, isActive);
    }
}

