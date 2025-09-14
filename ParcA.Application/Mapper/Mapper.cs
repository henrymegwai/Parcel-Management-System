using System.Linq;
using Parca.Application.Dtos;
using Parca.Domain.Entities;

namespace Parca.Application.Mapper;

public static class Mapper
{
    public static DepartmentDto MapToDto(this Department department)
    {
        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            MinWeight = department.MinWeight,
            MaxWeight = department.MaxWeight,
            IsActive = department.IsActive,
            ProcessingRuleName = department.ProcessingRule?.Name ?? string.Empty,
            ProcessingRuleId = department.ProcessingRuleId,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt,
        };
    }
    
    public static ProcessingRuleDto MapToDto(this ProcessingRule rule)
    {
        return new ProcessingRuleDto
        {
            Id = rule.Id,
            Name = rule.Name,
            Description = rule.Description,
            HighValueThreshold = rule.HighValueThreshold,
            IsActive = rule.IsActive,
            CreatedAt = rule.CreatedAt,
            UpdatedAt = rule.UpdatedAt,
            Departments = rule.Departments.Select(x=>x.MapToDto()).ToList()
        };
        
    }
    
    public static ParcelProcessingResultDto MapToDto(this ParcelProcessingResult parcelProcessing)
    {
        return new ParcelProcessingResultDto
        {
            ParcelId = parcelProcessing.ParcelId, AssignedDepartment = parcelProcessing.AssignedDepartment};
    }
}