namespace Parca.Application.Dtos;

public class PendingApprovalDto
{
    public int ParcelProcessingResultId { get; set; }
    public int ParcelId { get; set; }
    public int ContainerId { get; set; }
    public string ContainerIdString { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Value { get; set; }
    public string AssignedDepartment { get; set; } = string.Empty;
    public string ProcessingNotes { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}


