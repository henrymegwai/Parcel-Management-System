namespace Parca.Domain.Entities;

public sealed class Address : BaseEntity
{
    public int RecipientId { get; init; }
    public string Street { get; init; } = string.Empty;
    public string HouseNumber { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public Recipient? Recipient { get; set; }
}

