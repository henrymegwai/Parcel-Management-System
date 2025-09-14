using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Parca.Domain.Entities;

namespace Parca.Persistence.Configurations;

public class ParcelConfiguration : IEntityTypeConfiguration<Parcel>
{
    public void Configure(EntityTypeBuilder<Parcel> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
        
        builder.Property(e => e.Weight)
            .IsRequired()
            .HasPrecision(10, 2);
            
        builder.Property(e => e.Value)
            .IsRequired()
            .HasPrecision(10, 2);
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
            
        builder.HasOne(e => e.Container)
            .WithMany(e => e.Parcels)
            .HasForeignKey(e => e.ContainerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

