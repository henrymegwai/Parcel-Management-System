using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Parca.Domain.Entities;

namespace Parca.Persistence.Configurations;

public class RecipientConfiguration : IEntityTypeConfiguration<Recipient>
{
    public void Configure(EntityTypeBuilder<Recipient> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
            
        builder.HasOne(e => e.Parcel)
            .WithOne(e => e.Recipient)
            .HasForeignKey<Recipient>(e => e.ParcelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

