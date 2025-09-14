namespace Parca.Application.Dtos;

public class GetParcelProcessingResultsRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? Status { get; set; }
    public string? AssignedDepartment { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SortBy { get; set; } = "ProcessedAt";
    public string? SortDirection { get; set; } = "desc"; // asc or desc
}

