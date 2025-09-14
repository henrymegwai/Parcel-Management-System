# Test Data Factory

This directory contains factory classes for creating test data used across the unit tests.

## DepartmentTestDataFactory

The `DepartmentTestDataFactory` provides static methods to create Department entities for testing purposes.

### Available Methods

#### List Methods
- `CreateSampleDepartments()` - Creates a list of 3 departments (2 active, 1 inactive) with different weight ranges
- `CreateAllActiveDepartments()` - Creates a list of 2 active departments
- `CreateAllInactiveDepartments()` - Creates a list of 2 inactive departments  
- `CreateDepartmentsWithNullProcessingRule()` - Creates a list with 1 department that has null ProcessingRule
- `CreateLargeNumberOfDepartments(int count = 100)` - Creates a configurable number of departments (default 100)

#### Single Department Methods
- `CreateSingleDepartment(...)` - Creates a single department with customizable parameters
- `CreateOverlappingDepartment(...)` - Creates a department specifically for testing weight range overlap scenarios
- `CreateDuplicateNameDepartment(...)` - Creates a department specifically for testing duplicate name scenarios

### Usage Examples

```csharp
// Using the factory in tests
using Parca.UnitTests.TestData;

// Create sample departments
var departments = DepartmentTestDataFactory.CreateSampleDepartments();

// Create a single department with custom parameters
var department = DepartmentTestDataFactory.CreateSingleDepartment(
    id: 1,
    name: "Test Department",
    minWeight: 0,
    maxWeight: 10,
    processingRuleId: 1,
    isActive: true
);

// Create departments for specific test scenarios
var overlappingDept = DepartmentTestDataFactory.CreateOverlappingDepartment();
var duplicateNameDept = DepartmentTestDataFactory.CreateDuplicateNameDepartment();
```

### Benefits

1. **Reduces Code Duplication** - Common test data creation logic is centralized
2. **Improves Maintainability** - Changes to test data structure only need to be made in one place
3. **Consistency** - Ensures all tests use the same data structure and patterns
4. **Readability** - Test methods become more focused on the test logic rather than data setup
5. **Flexibility** - Easy to create variations of test data for different scenarios

### Future Extensions

Additional factory methods can be added for:
- ProcessingRule test data
- Container test data  
- Parcel test data
- Other domain entities as needed

