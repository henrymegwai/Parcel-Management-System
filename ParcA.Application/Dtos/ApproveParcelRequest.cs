namespace Parca.Application.Dtos;

public class ApproveParcelRequest
{
    public int ParcelProcessingResultId { get; set; }
    public bool IsApproved { get; set; }
    public string? ApprovalNotes { get; set; }
}
