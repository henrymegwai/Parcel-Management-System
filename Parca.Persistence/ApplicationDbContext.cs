using Microsoft.EntityFrameworkCore;
using Parca.Domain.Entities;
using Parca.Persistence.Common;

namespace Parca.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Container> Containers { get; set; }
    public DbSet<Parcel> Parcels { get; set; }
    public DbSet<Recipient> Recipients { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<ParcelProcessingResult> ParcelProcessingResults { get; set; }
    public DbSet<ProcessingRule> ProcessingRules { get; set; }
    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}