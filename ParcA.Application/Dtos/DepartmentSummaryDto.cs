using System.Collections.Generic;

namespace Parca.Application.Dtos;

public class DepartmentSummaryDto
{
    public int TotalDepartments { get; set; }
    public int ActiveDepartments { get; set; }
    public int InactiveDepartments { get; set; }
    public List<DepartmentDto> Departments { get; set; } = new();
}

