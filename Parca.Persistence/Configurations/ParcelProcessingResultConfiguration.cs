using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Parca.Domain.Entities;

namespace Parca.Persistence.Configurations;

public class ParcelProcessingResultConfiguration : IEntityTypeConfiguration<ParcelProcessingResult>
{
    public void Configure(EntityTypeBuilder<ParcelProcessingResult> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedOnAdd();
        
        builder.Property(e => e.AssignedDepartment)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.ContainerId)
            .IsRequired();
            
        builder.Property(e => e.ProcessingNotes)
            .HasMaxLength(500);
            
        builder.Property(e => e.ProcessedAt)
            .IsRequired();
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
            
        builder.HasOne(e => e.Parcel)
            .WithMany()
            .HasForeignKey(e => e.ParcelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

