using System.Collections.Generic;

namespace Parca.Application.Dtos;

public class ProcessingSummaryDto
{
    public int TotalParcels { get; set; }
    public int MailDepartmentCount { get; set; }
    public int RegularDepartmentCount { get; set; }
    public int HeavyDepartmentCount { get; set; }
    public int InsuranceApprovalRequiredCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal TotalWeight { get; set; }
    public List<ParcelProcessingResultDto> Results { get; set; } = new();
} 
