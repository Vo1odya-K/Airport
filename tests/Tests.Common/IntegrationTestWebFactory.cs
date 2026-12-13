using Application.Common.Interfaces;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Testcontainers.PostgreSql;
using Tests.Common.Services;
using Xunit;

namespace Tests.Common;

public class IntegrationTestWebFactory
    : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer =
        new PostgreSqlBuilder("postgres:latest")
            .WithDatabase("test-airport-db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            RegisterDatabase(services);
            RegisterTestServices(services);
        }).ConfigureAppConfiguration((_, config) =>
        {
            config
                .AddJsonFile("appsettings.Test.json")
                .AddEnvironmentVariables();
        });
    }

    private void RegisterDatabase(
        IServiceCollection services)
    {
        services.RemoveServiceByType(
            typeof(DbContextOptions<ApplicationDbContext>));

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(
            _dbContainer.GetConnectionString());

        dataSourceBuilder.EnableDynamicJson();

        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options =>
            options
                .UseNpgsql(
                    dataSource,
                    builder => builder.MigrationsAssembly(
                        typeof(ApplicationDbContext)
                            .Assembly.FullName))
                .UseSnakeCaseNamingConvention()
                .ConfigureWarnings(w =>
                    w.Ignore(
                        CoreEventId.ManyServiceProvidersCreatedWarning)));
    }

    private static void RegisterTestServices(
        IServiceCollection services)
    {
        services.RemoveAll<INotificationService>();

        services.AddSingleton<TestNotificationService>();

        services.AddSingleton<INotificationService>(
            provider => provider
                .GetRequiredService<TestNotificationService>());

        services.RemoveAll<IFileStorage>();

        services.AddSingleton<TestFileStorage>();

        services.AddSingleton<IFileStorage>(
            provider => provider
                .GetRequiredService<TestFileStorage>());
    }

    public Task InitializeAsync()
        => _dbContainer.StartAsync();

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();

        await _dbContainer.DisposeAsync();
    }
}

public static class TestFactoryExtensions
{
    public static void RemoveServiceByType(
        this IServiceCollection services,
        Type serviceType)
    {
        var descriptor = services.SingleOrDefault(
            d => d.ServiceType == serviceType);

        if (descriptor is not null)
        {
            services.Remove(descriptor);
        }
    }
}