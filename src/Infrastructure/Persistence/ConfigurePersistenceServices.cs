using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Infrastructure.Persistence.Services;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(warnings =>
            {
                warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
            }));

        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddRepositories();
    }

    private static void AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<FlightRepository>();

        services.AddScoped<IFlightRepository>(
            provider => provider.GetRequiredService<FlightRepository>());

        services.AddScoped<IFlightQueries>(
            provider => provider.GetRequiredService<FlightRepository>());

        services.AddScoped<FlightCategoryRepository>();

        services.AddScoped<IFlightCategoryRepository>(
            provider => provider.GetRequiredService<FlightCategoryRepository>());

        services.AddScoped<IFlightCategoryQueries>(
            provider => provider.GetRequiredService<FlightCategoryRepository>());
    }
}