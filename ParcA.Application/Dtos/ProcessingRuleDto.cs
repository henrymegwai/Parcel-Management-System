using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Parca.Application.Dtos;

public class ProcessingRuleDto
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public decimal HighValueThreshold { get; set; }
    
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<DepartmentDto> Departments { get; set; } = new();
}
