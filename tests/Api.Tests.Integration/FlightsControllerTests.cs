using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Flights;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Flights;
using Xunit;

namespace Api.Tests.Integration;

public class FlightsControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Flight _firstTestFlight = FlightsTestData.FirstTestFlight();
    private readonly Flight _secondTestFlight = FlightsTestData.SecondTestFlight();
    private readonly string _flightsRoute = "flights";
    private readonly string _longDestination = new('A', 200);

    [Fact]
    public async Task ShouldCreateFlight()
    {
        var request = new CreateFlightDto(_firstTestFlight.FlightNumber, _firstTestFlight.Destination, _firstTestFlight.DepartureTime, _firstTestFlight.SeatsCount, _firstTestFlight.Status);

        var response = await Client.PostAsJsonAsync(_flightsRoute, request);

        response.IsSuccessStatusCode.Should().BeTrue();
        var responseDto = await response.Content.ReadFromJsonAsync<FlightDto>();
        responseDto.Should().NotBeNull();

        var dbFlight = await Context.Flights.FirstOrDefaultAsync(x => x.Id == new FlightId(responseDto.Id));
        dbFlight.Should().NotBeNull();
        dbFlight.FlightNumber.Should().Be(_firstTestFlight.FlightNumber);
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseFlightNumberAlreadyTaken()
    {
        var request = new CreateFlightDto(_secondTestFlight.FlightNumber, _longDestination, DateTime.UtcNow.AddDays(5), 120, FlightStatus.Delayed);

        var response = await Client.PostAsJsonAsync(_flightsRoute, request);

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseRequestIsInvalid()
    {
        var invalidRequest = new CreateFlightDto("", "Short", DateTime.UtcNow.AddDays(1), -10, FlightStatus.Scheduled);

        var response = await Client.PostAsJsonAsync(_flightsRoute, invalidRequest);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var count = await Context.Flights.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseFlightNumberAlreadyTaken()
    {
        var thirdFlight = Flight.New(FlightId.New(), "EF-789", _longDestination, DateTime.UtcNow.AddDays(3), 200, FlightStatus.Boarding);
        await Context.Flights.AddAsync(thirdFlight);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var updateDto = new UpdateFlightDto(_secondTestFlight.FlightNumber, _longDestination, DateTime.UtcNow.AddDays(4), 150, FlightStatus.Scheduled);

        var response = await Client.PutAsJsonAsync($"{_flightsRoute}/{thirdFlight.Id.Value}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbFlight2 = await Context.Flights.AsNoTracking().FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);
        var dbFlight3 = await Context.Flights.AsNoTracking().FirstOrDefaultAsync(x => x.Id == thirdFlight.Id);

        dbFlight2?.FlightNumber.Should().Be(_secondTestFlight.FlightNumber);
        dbFlight3?.FlightNumber.Should().Be(thirdFlight.FlightNumber);
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseFlightNotFound()
    {
        var nonExistentId = Guid.NewGuid();
        var updateDto = new UpdateFlightDto("XX-999", _longDestination, DateTime.UtcNow.AddDays(2), 100, FlightStatus.Scheduled);

        var response = await Client.PutAsJsonAsync($"{_flightsRoute}/{nonExistentId}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteFlight()
    {
        var response = await Client.DeleteAsync($"{_flightsRoute}/{_secondTestFlight.Id.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var dbFlight = await Context.Flights.FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);
        dbFlight.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteFlightBecauseFlightNotFound()
    {
        var nonExistentId = Guid.NewGuid();

        var response = await Client.DeleteAsync($"{_flightsRoute}/{nonExistentId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbFlight = await Context.Flights.FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);
        dbFlight.Should().NotBeNull();
    }

    public async Task InitializeAsync()
    {
        await Context.Flights.AddAsync(_secondTestFlight);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Flights.RemoveRange(Context.Flights);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}