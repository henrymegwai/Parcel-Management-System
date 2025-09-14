using System;

namespace Parca.Domain;

public class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}