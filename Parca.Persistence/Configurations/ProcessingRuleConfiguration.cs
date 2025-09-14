using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Parca.Domain.Entities;

namespace Parca.Persistence.Configurations;

public class ProcessingRuleConfiguration : IEntityTypeConfiguration<ProcessingRule>
{
    public void Configure(EntityTypeBuilder<ProcessingRule> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.HasIndex(e => e.Name)
            .IsUnique();
            
        builder.Property(e => e.Description)
            .HasMaxLength(500);
            
        builder.Property(e => e.IsActive)
            .IsRequired();
            
        builder.Property(e => e.CreatedAt)
            .IsRequired();
            
        builder.Property(e => e.UpdatedAt)
            .IsRequired(false);
            
        builder.HasMany(e => e.Departments)
            .WithOne(d => d.ProcessingRule)
            .HasForeignKey(d => d.ProcessingRuleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}