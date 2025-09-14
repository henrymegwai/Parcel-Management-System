using System.ComponentModel.DataAnnotations;

namespace Parca.Api.Contracts;

public class UpdateProcessingRuleRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [Range(0, 1000000)]
    public decimal HighValueThreshold { get; set; }
    
    public bool IsActive { get; set; }
}
