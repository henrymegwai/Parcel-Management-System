namespace Parca.Application.Dtos;

public class ParcelProcessingResultDtoNew
{
    public int Id { get; set; }
    public int ParcelId { get; set; }
    public int ContainerId { get; set; }
    public string ContainerIdString { get; set; } = string.Empty;
    public string? RecipientName { get; set; }
    public string? Address { get; set; }
    public decimal Weight { get; set; }
    public decimal Value { get; set; }
    public string? AssignedDepartment { get; set; }
    public bool RequiresInsuranceApproval { get; set; }
    public string? ProcessingNotes { get; set; }
    public DateTime ProcessedAt { get; set; }
    public string Status { get; set; } = "Assigned";
    public DateTime? ApprovedAt { get; set; }
    public string? ApprovalNotes { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}

