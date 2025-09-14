using System.ComponentModel.DataAnnotations;

namespace Parca.Domain.Entities;

public sealed class Department : BaseEntity
{
    public int ProcessingRuleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; init; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal MinWeight { get; set; }
    
    [Required]
    [Range(0, double.MaxValue)]
    public decimal MaxWeight { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    // Navigation property
    public ProcessingRule ProcessingRule { get; init; } = null!;
}

