using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Parca.Domain.Entities;

namespace Parca.Persistence.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Description)
            .HasMaxLength(500);
            
        builder.Property(e => e.MinWeight)
            .IsRequired()
            .HasPrecision(10, 2);
        
        builder.Property(e => e.MaxWeight)
            .IsRequired()
            .HasPrecision(10, 2);
            
        /*builder.Property(e => e.MinValue)
            .IsRequired()
            .HasPrecision(10, 2);
            
        builder.Property(e => e.MaxValue)
            .IsRequired()
            .HasPrecision(10, 2);*/
        
        builder.Property(e => e.IsActive)
            .IsRequired();
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
            
        builder.HasOne(e => e.ProcessingRule)
            .WithMany(e => e.Departments)
            .HasForeignKey(e => e.ProcessingRuleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}