using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Parca.Domain.Entities;

namespace Parca.Persistence.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Street)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.HouseNumber)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(e => e.PostalCode)
            .IsRequired()
            .HasMaxLength(10);
            
        builder.Property(e => e.City)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
            
        builder.HasOne(e => e.Recipient)
            .WithOne(e => e.Address)
            .HasForeignKey<Address>(e => e.RecipientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}