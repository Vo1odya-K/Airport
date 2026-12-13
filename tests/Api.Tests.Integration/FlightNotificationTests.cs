using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.FlightCategories;
using Domain.Flights;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.FlightCategories;
using Tests.Data.Flights;
using Xunit;

namespace Api.Tests.Integration;

public class FlightNotificationTests
    : BaseIntegrationTest, IAsyncLifetime
{
    private readonly FlightCategory _category =
        FlightCategoriesTestData.International();

    private readonly Flight _existingFlight;

    private const string FlightsRoute = "flights";

    public FlightNotificationTests(
        IntegrationTestWebFactory factory)
        : base(factory)
    {
        _existingFlight = FlightsTestData.SecondTestFlight(
            _category.Id);
    }

    [Fact]
    public async Task ShouldNotifyAfterFlightCreation()
    {
        // Arrange
        var request = CreateValidRequest();

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Created);

        var result = await response.Content
            .ReadFromJsonAsync<FlightDto>();

        result.Should().NotBeNull();

        var flightId = new FlightId(result!.Id);

        NotificationService.Notifications
            .Should()
            .ContainSingle()
            .Which.Should().Be(flightId);

        var flightExists = await Context.Flights
            .AnyAsync(x => x.Id == flightId);

        flightExists.Should().BeTrue();
    }

    [Fact]
    public async Task ShouldNotNotifyWhenFlightNumberAlreadyExists()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            FlightNumber = _existingFlight.FlightNumber
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);

        NotificationService.Notifications
            .Should()
            .BeEmpty();

        var flightsCount = await Context.Flights
            .CountAsync();

        flightsCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotNotifyWhenRequestIsInvalid()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            FlightNumber = "",
            Title = "",
            SeatsCount = -10
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        NotificationService.Notifications
            .Should()
            .BeEmpty();

        var flightsCount = await Context.Flights
            .CountAsync();

        flightsCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotNotifyWhenCategoryNotFound()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            CategoryIds = new[]
            {
                Guid.NewGuid()
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);

        NotificationService.Notifications
            .Should()
            .BeEmpty();

        var flightsCount = await Context.Flights
            .CountAsync();

        flightsCount.Should().Be(1);
    }

    private CreateFlightDto CreateValidRequest()
        => new(
            FlightNumber: "NT-123",
            Destination: "Warsaw",
            DepartureTime: DateTime.UtcNow.AddDays(5),
            SeatsCount: 180,
            Status: FlightStatus.Delayed,
            Title: "Notification test flight",
            Description: "Flight for notification testing",
            CategoryIds: new[]
            {
                _category.Id.Value
            },
            Attributes: new FlightAttributesDto(
                "A",
                "12",
                "Boeing 737"));

    public async Task InitializeAsync()
    {
        ClearTestServices();

        await Context.FlightCategories.AddAsync(
            _category);

        await Context.Flights.AddAsync(
            _existingFlight);

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }

    public Task DisposeAsync()
        => CleanupAsync();
}