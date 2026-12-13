using Api.Modules.Errors;
using Infrastructure.Settings;

namespace Api.Modules;

public static class SetupModule
{
    public static void SetupServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<ValidationExceptionFilter>();
        });

        services.AddCors(configuration);
    }

    private static void AddCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
                           .GetSection(ApplicationSettings.SectionName)
                           .Get<ApplicationSettings>()
                       ?? new ApplicationSettings();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy
                    .WithOrigins(settings.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
    }
}