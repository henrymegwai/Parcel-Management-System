using System.ComponentModel.DataAnnotations;

namespace Parca.Application.Dtos;

public class CreateDepartmentRequest
{
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public decimal MinWeight { get; set; }
    
    public decimal MaxWeight { get; set; }
    
    public decimal MinValue { get; set; }
    
    public decimal MaxValue { get; set; }
    
    public int? ProcessingRuleId { get; set; }
}
