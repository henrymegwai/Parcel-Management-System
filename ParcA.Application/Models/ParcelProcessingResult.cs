using Parca.Domain.Entities;
namespace Parca.Application.Results;

public class ParcelProcessingResult
{
    public Parcel Parcel { get; set; } = new();
    public string AssignedDepartment { get; set; } = string.Empty;
    public bool RequiresInsuranceApproval { get; set; }
    public string ProcessingNotes { get; set; } = string.Empty;
}