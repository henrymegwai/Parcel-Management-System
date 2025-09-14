using System.ComponentModel.DataAnnotations;

namespace Parca.Application.Dtos;

public class UpdateDepartmentRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal MinWeight { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal MaxWeight { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal MinValue { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal MaxValue { get; set; }
    
    public bool IsActive { get; set; }
    public int? ProcessingRuleId { get; set; }
}
