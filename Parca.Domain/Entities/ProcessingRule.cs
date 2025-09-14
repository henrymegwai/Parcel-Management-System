namespace Parca.Domain.Entities;

public sealed class ProcessingRule : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal HighValueThreshold { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Department> Departments { get; init; } = new List<Department>();
}
