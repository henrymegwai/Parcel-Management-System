namespace Parca.Domain.Entities;

public sealed class Recipient : BaseEntity
{
    public int ParcelId { get; init; }
    public string Name { get; set; } = string.Empty;
    public Address? Address { get; set; }
    public Parcel? Parcel { get; init; }
}

