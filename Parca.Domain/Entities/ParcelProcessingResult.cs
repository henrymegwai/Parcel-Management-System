using System;
using System.ComponentModel.DataAnnotations;

namespace Parca.Domain.Entities;

public sealed class ParcelProcessingResult : BaseEntity
{
    public int ParcelId { get; init; }
    
    public int ContainerId { get; init; }
    public string AssignedDepartment { get; init; } = string.Empty;
    
    public bool RequiresInsuranceApproval { get; init; }
    
    public string ProcessingNotes { get; init; } = string.Empty;
    
    public DateTime ProcessedAt { get; init; } = DateTime.UtcNow;
    
    public string Status { get; set; } = "Assigned"; // Assigned, PendingForApproval, Approved, Rejected
    
    public DateTime? ApprovedAt { get; set; }
    
    public string? ApprovalNotes { get; set; }
    
    public Parcel Parcel { get; init; } = null!;
}

