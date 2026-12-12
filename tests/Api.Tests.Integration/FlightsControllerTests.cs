
using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Flights;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Flights;
using Xunit;
using Domain.FlightCategories;

namespace Api.Tests.Integration;

public class FlightsControllerTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly Flight _firstTestFlight = FlightsTestData.FirstTestFlight();
    private readonly Flight _secondTestFlight = FlightsTestData.SecondTestFlight();
    private readonly string _flightsRoute = "flights";
    private readonly string _longDestination = new('A', 200);
    private readonly FlightCategory _testCategory = FlightCategory.New(FlightCategoryId.New(), "International");

    [Fact]
    public async Task ShouldCreateFlight()
    {
        var request = new CreateFlightDto(
            _firstTestFlight.FlightNumber,
            _firstTestFlight.Destination,
            _firstTestFlight.DepartureTime,
            _firstTestFlight.SeatsCount,
            _firstTestFlight.Status,
            "Test international flight",
            "Test flight description",
            new[] { _testCategory.Id.Value },
            new FlightAttributesDto(
                "A",
                "12",
                "Boeing 737"));

        var response = await Client.PostAsJsonAsync(
            _flightsRoute,
            request);

        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content
            .ReadFromJsonAsync<FlightDto>();

        responseDto.Should().NotBeNull();

        var dbFlight = await Context.Flights
            .Include(x => x.CategoryLinks)
            .FirstOrDefaultAsync(
                x => x.Id == new FlightId(responseDto!.Id));

        dbFlight.Should().NotBeNull();

        dbFlight!.FlightNumber.Should()
            .Be(_firstTestFlight.FlightNumber);

        dbFlight.Title.Should()
            .Be(request.Title);

        dbFlight.Description.Should()
            .Be(request.Description);

        dbFlight.Attributes.Terminal.Should()
            .Be("A");

        dbFlight.Attributes.Gate.Should()
            .Be("12");

        dbFlight.Attributes.AircraftModel.Should()
            .Be("Boeing 737");

        dbFlight.CategoryLinks.Should()
            .ContainSingle(x => x.CategoryId == _testCategory.Id);
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseFlightNumberAlreadyTaken()
    {
        var request = new CreateFlightDto(
            _secondTestFlight.FlightNumber,
            _longDestination,
            DateTime.UtcNow.AddDays(5),
            120,
            FlightStatus.Delayed,
            "Duplicate number test",
            "Test flight description",
            new[] { _testCategory.Id.Value });

        var response = await Client.PostAsJsonAsync(
            _flightsRoute,
            request);

        response.IsSuccessStatusCode.Should().BeFalse();

        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseRequestIsInvalid()
    {
        var invalidRequest = new CreateFlightDto(
            "",
            "",
            DateTime.UtcNow.AddDays(1),
            -10,
            FlightStatus.Scheduled,
            "",
            "",
            Array.Empty<Guid>());

        var response = await Client.PostAsJsonAsync(
            _flightsRoute,
            invalidRequest);

        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var count = await Context.Flights.CountAsync();

        count.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseFlightNumberAlreadyTaken()
    {
        var thirdFlight = Flight.New(
            FlightId.New(),
            "EF-789",
            _longDestination,
            DateTime.UtcNow.AddDays(3),
            200,
            FlightStatus.Boarding);

        await Context.Flights.AddAsync(thirdFlight);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var updateDto = new UpdateFlightDto(
            _secondTestFlight.FlightNumber,
            "Berlin",
            DateTime.UtcNow.AddDays(4),
            150,
            FlightStatus.Scheduled,
            "Duplicate flight title",
            "Duplicate flight description",
            new[] { _testCategory.Id.Value },
            new FlightAttributesDto(
                "B",
                "15",
                "Airbus A320"),
            thirdFlight.Id.Value);

        var response = await Client.PutAsJsonAsync(
            $"{_flightsRoute}/{thirdFlight.Id.Value}",
            updateDto);

        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);

        Context.ChangeTracker.Clear();

        var dbFlight2 = await Context.Flights
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);

        var dbFlight3 = await Context.Flights
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == thirdFlight.Id);

        dbFlight2?.FlightNumber.Should()
            .Be(_secondTestFlight.FlightNumber);

        dbFlight3?.FlightNumber.Should()
            .Be(thirdFlight.FlightNumber);
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseFlightNotFound()
    {
        var nonExistentId = Guid.NewGuid();

        var updateDto = new UpdateFlightDto(
            "XX-999",
            "Berlin",
            DateTime.UtcNow.AddDays(2),
            100,
            FlightStatus.Scheduled,
            "Not found flight title",
            "Not found flight description",
            new[] { _testCategory.Id.Value },
            new FlightAttributesDto(
                "A",
                "10",
                "Boeing 737"),
            nonExistentId);

        var response = await Client.PutAsJsonAsync(
            $"{_flightsRoute}/{nonExistentId}",
            updateDto);

        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldDeleteFlight()
    {
        var response = await Client.DeleteAsync(
            $"{_flightsRoute}/{_secondTestFlight.Id.Value}");

        response.StatusCode.Should()
            .Be(HttpStatusCode.NoContent);

        var dbFlight = await Context.Flights
            .FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);

        dbFlight.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteFlightBecauseFlightNotFound()
    {
        var nonExistentId = Guid.NewGuid();

        var response = await Client.DeleteAsync(
            $"{_flightsRoute}/{nonExistentId}");

        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);

        var dbFlight = await Context.Flights
            .FirstOrDefaultAsync(x => x.Id == _secondTestFlight.Id);

        dbFlight.Should().NotBeNull();
    }

    public async Task InitializeAsync()
    {
        await Context.FlightCategories.AddAsync(_testCategory);

        await Context.Flights.AddAsync(_secondTestFlight);

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Flights.RemoveRange(Context.Flights);

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();

        Context.FlightCategories.RemoveRange(
            Context.FlightCategories);

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }
}
