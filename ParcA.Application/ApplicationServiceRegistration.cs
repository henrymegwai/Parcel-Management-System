using Microsoft.Extensions.DependencyInjection;
using Parca.Infrastructure;
using FluentValidation;
using Parca.Application.Common;
using Parca.Application.Interfaces;

namespace Parca.Application;

public static class ApplicationServiceRegistration
{
    public static void AddApplicationServices(this IServiceCollection services, string connectionString)
    {
        var assembly = typeof(ApplicationServiceRegistration).Assembly;
        
        // Configure MediatR
        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(assembly);
        });

        // Configure FluentValidation
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<IDateTimeHelper, DateTimeHelper>();
        
        services.AddInfrastructureServices(connectionString);
    }
}