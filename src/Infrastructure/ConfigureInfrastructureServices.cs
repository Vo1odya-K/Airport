using Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Services;
using Application.Common.Interfaces;


namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static void AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddPersistenceServices(configuration);

        services.AddScoped<
            INotificationService,
            NotificationService>();

        services.AddScoped<
            IFileStorage,
            FileStorage>();
    }
}