namespace Parca.Domain.Entities;

public sealed class Parcel : BaseEntity
{
    public int ContainerId { get; init; }
    public decimal Weight { get; init; }
    public decimal Value { get; init; }
    public Recipient? Recipient { get; init; }
    public Container? Container { get; init; }
}

