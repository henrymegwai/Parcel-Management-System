using System;
using System.ComponentModel.DataAnnotations;

namespace Parca.Application.Dtos;

public class DepartmentDto
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    public decimal MinWeight { get; set; }
    public decimal MaxWeight { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? ProcessingRuleId { get; set; }
    public string? ProcessingRuleName { get; set; }
} 
