using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.Services;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest
    : IClassFixture<IntegrationTestWebFactory>
{
    private readonly IServiceScope _scope;

    protected readonly ApplicationDbContext Context;

    protected readonly HttpClient Client;

    protected readonly TestNotificationService NotificationService;

    protected readonly TestFileStorage FileStorage;

    protected BaseIntegrationTest(
        IntegrationTestWebFactory factory)
    {
        _scope = factory.Services.CreateScope();

        Context = _scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        NotificationService = factory.Services
            .GetRequiredService<TestNotificationService>();

        FileStorage = factory.Services
            .GetRequiredService<TestFileStorage>();

        Client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
    }

    protected async Task ClearDatabase()
    {
        Context.ChangeTracker.Clear();

        await Context.FlightImages.ExecuteDeleteAsync();

        await Context.FlightCategoryLinks.ExecuteDeleteAsync();

        await Context.Flights.ExecuteDeleteAsync();

        await Context.FlightCategories.ExecuteDeleteAsync();

        Context.ChangeTracker.Clear();
    }

    protected void ClearTestServices()
    {
        NotificationService.Clear();

        FileStorage.Clear();
    }

    protected async Task CleanupAsync()
    {
        try
        {
            await ClearDatabase();
        }
        finally
        {
            ClearTestServices();

            Client.Dispose();

            _scope.Dispose();
        }
    }
}