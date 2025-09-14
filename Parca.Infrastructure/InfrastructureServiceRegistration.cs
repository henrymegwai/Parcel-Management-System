using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Parca.Infrastructure.Services;
using Parca.Persistence;
using Parca.Persistence.Common;
using Parca.Persistence.Repositories;

namespace Parca.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static void AddInfrastructureServices(this IServiceCollection services,
        string connectionString)
    {
        AddDatabaseSetUp(services, connectionString);

        // Register repository
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());

        // Register services
        services.AddScoped<IParcelProcessingService, ParcelProcessingService>();
        services.AddScoped<IXmlParserService, XmlParserService>();
    }
    
    private static void AddDatabaseSetUp(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString, b => 
                b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
                .EnableDetailedErrors());
        
        // Apply migrations on startup
        using var scope = services.BuildServiceProvider().CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        context.Database.Migrate();
    }
}
