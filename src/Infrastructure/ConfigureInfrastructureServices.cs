using Application.Common.Interfaces;
using Infrastructure.Persistence;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructureServices
{
    public static void AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ApplicationSettings>(
            configuration.GetSection(
                ApplicationSettings.SectionName));

        services.AddPersistenceServices(configuration);

        services.AddScoped<
            INotificationService,
            NotificationService>();

        services.AddScoped<
            IFileStorage,
            FileStorage>();
    }
}