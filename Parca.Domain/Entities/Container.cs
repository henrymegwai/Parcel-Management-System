using System;
using System.Collections.Generic;

namespace Parca.Domain.Entities;

public sealed class Container : BaseEntity
{
    public string ContainerId { get; init; } = string.Empty;
    public DateTime ShippingDate { get; init; }
    public ICollection<Parcel> Parcels { get; set; } = new List<Parcel>();
}

