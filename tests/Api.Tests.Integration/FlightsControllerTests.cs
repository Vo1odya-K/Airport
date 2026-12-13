using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.FlightCategories;
using Domain.Flights;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.FlightCategories;
using Tests.Data.Flights;
using Xunit;

namespace Api.Tests.Integration;

public class FlightsControllerTests
    : BaseIntegrationTest, IAsyncLifetime
{
    private readonly FlightCategory _internationalCategory =
        FlightCategoriesTestData.International();

    private readonly FlightCategory _domesticCategory =
        FlightCategoriesTestData.Domestic();

    private readonly FlightCategory _charterCategory =
        FlightCategoriesTestData.Charter();

    private readonly Flight _firstTestFlight =
        FlightsTestData.FirstTestFlight();

    private readonly Flight _secondTestFlight;

    private const string FlightsRoute = "flights";

    public FlightsControllerTests(
        IntegrationTestWebFactory factory)
        : base(factory)
    {
        _secondTestFlight = FlightsTestData.SecondTestFlight(
            _internationalCategory.Id,
            _domesticCategory.Id);
    }    
    
    [Fact]
    public async Task ShouldGetAllFlightsWithCategories()
    {
        // Arrange
        var categoryIds = new[]
        {
            _internationalCategory.Id.Value,
            _domesticCategory.Id.Value
        };

        // Act
        var response = await Client.GetAsync(FlightsRoute);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var flights = await response.Content
            .ReadFromJsonAsync<List<FlightDto>>();

        flights.Should().NotBeNull();
        flights!.Should().ContainSingle();

        var flight = flights!.Single();

        flight.Id.Should().Be(_secondTestFlight.Id.Value);

        flight.Title.Should().Be(_secondTestFlight.Title);

        flight.CategoryIds.Should()
            .BeEquivalentTo(categoryIds);

        flight.Categories.Select(x => x.Id)
            .Should()
            .BeEquivalentTo(categoryIds);

        flight.Categories.Select(x => x.Name)
            .Should()
            .BeEquivalentTo(new[]
            {
                _internationalCategory.Name,
                _domesticCategory.Name
            });
    }

    [Fact]
    public async Task ShouldGetExistingFlight()
    {
        // Arrange
        var flightId = _secondTestFlight.Id.Value;

        // Act
        var response = await Client.GetAsync(
            $"{FlightsRoute}/{flightId}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var result = await response.Content
            .ReadFromJsonAsync<FlightDto>();

        result.Should().NotBeNull();

        result!.Id.Should().Be(flightId);

        result.FlightNumber.Should()
            .Be(_secondTestFlight.FlightNumber);

        result.Title.Should()
            .Be(_secondTestFlight.Title);

        result.Description.Should()
            .Be(_secondTestFlight.Description);

        result.Categories.Should().HaveCount(2);

        result.Attributes.Terminal.Should()
            .Be(_secondTestFlight.Attributes.Terminal);

        result.Attributes.Gate.Should()
            .Be(_secondTestFlight.Attributes.Gate);

        result.Attributes.AircraftModel.Should()
            .Be(_secondTestFlight.Attributes.AircraftModel);
    }

    [Fact]
    public async Task ShouldNotGetFlightBecauseFlightNotFound()
    {
        // Arrange
        var flightId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync(
            $"{FlightsRoute}/{flightId}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldCreateFlight()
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
        result!.Id.Should().NotBeEmpty();

        result.CategoryIds.Should()
            .BeEquivalentTo(request.CategoryIds);

        var flight = await Context.Flights
            .AsNoTracking()
            .Include(x => x.CategoryLinks)
            .FirstOrDefaultAsync(
                x => x.Id == new FlightId(result.Id));

        flight.Should().NotBeNull();

        flight!.FlightNumber.Should()
            .Be(request.FlightNumber);

        flight.Title.Should().Be(request.Title);

        flight.Description.Should()
            .Be(request.Description);

        flight.Destination.Should()
            .Be(request.Destination);

        flight.SeatsCount.Should()
            .Be(request.SeatsCount);

        flight.Status.Should().Be(request.Status);

        flight.DepartureTime.Should().BeCloseTo(
            request.DepartureTime,
            TimeSpan.FromMilliseconds(1));

        flight.CreatedAt.Should().BeCloseTo(
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));

        flight.UpdatedAt.Should().BeNull();

        flight.Attributes.Terminal.Should()
            .Be(request.Attributes!.Terminal);

        flight.Attributes.Gate.Should()
            .Be(request.Attributes.Gate);

        flight.Attributes.AircraftModel.Should()
            .Be(request.Attributes.AircraftModel);

        flight.CategoryLinks
            .Select(x => x.CategoryId.Value)
            .Should()
            .BeEquivalentTo(request.CategoryIds);

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(2);
    }

    [Fact]
    public async Task ShouldCreateFlightWithoutAttributes()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            Attributes = null
        };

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

        var flight = await Context.Flights
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == new FlightId(result!.Id));

        flight.Should().NotBeNull();

        flight!.Attributes.Terminal.Should().BeNull();

        flight.Attributes.Gate.Should().BeNull();

        flight.Attributes.AircraftModel.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseFlightNumberAlreadyTaken()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            FlightNumber = _secondTestFlight.FlightNumber
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseTitleAlreadyTaken()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            Title = _secondTestFlight.Title
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseCategoryNotFound()
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();

        var request = CreateValidRequest() with
        {
            CategoryIds = new[]
            {
                _internationalCategory.Id.Value,
                missingCategoryId
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);

        var error = await response.Content.ReadAsStringAsync();

        error.Should().Contain(missingCategoryId.ToString());

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(1);

        var linksCount = await Context.FlightCategoryLinks
            .CountAsync();

        linksCount.Should().Be(2);
    }

    [Fact]
    public async Task ShouldNotCreateFlightBecauseRequestIsInvalid()
    {
        // Arrange
        var request = CreateValidRequest() with
        {
            FlightNumber = "",
            Title = "",
            Description = "",
            Destination = "",
            SeatsCount = -10,
            CategoryIds = Array.Empty<Guid>()
        };

        // Act
        var response = await Client.PostAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldUpdateFlightAndSynchronizeCategories()
    {
        // Arrange
        var request = CreateValidUpdateRequest();

        // Act
        var response = await Client.PutAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var result = await response.Content
            .ReadFromJsonAsync<FlightDto>();

        result.Should().NotBeNull();

        result!.CategoryIds.Should()
            .BeEquivalentTo(request.CategoryIds);

        Context.ChangeTracker.Clear();

        var flight = await Context.Flights
            .AsNoTracking()
            .Include(x => x.CategoryLinks)
            .FirstOrDefaultAsync(
                x => x.Id == _secondTestFlight.Id);

        flight.Should().NotBeNull();

        flight!.FlightNumber.Should()
            .Be(request.FlightNumber);

        flight.Title.Should().Be(request.Title);

        flight.Description.Should()
            .Be(request.Description);

        flight.Destination.Should()
            .Be(request.Destination);

        flight.SeatsCount.Should()
            .Be(request.SeatsCount);

        flight.Status.Should().Be(request.Status);

        flight.DepartureTime.Should().BeCloseTo(
            request.DepartureTime,
            TimeSpan.FromMilliseconds(1));

        flight.CreatedAt.Should().BeCloseTo(
            _secondTestFlight.CreatedAt,
            TimeSpan.FromMilliseconds(1));

        flight.UpdatedAt.Should().NotBeNull();

        flight.UpdatedAt!.Value.Should().BeCloseTo(
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));

        flight.Attributes.Terminal.Should()
            .Be(request.Attributes!.Terminal);

        flight.Attributes.Gate.Should()
            .Be(request.Attributes.Gate);

        flight.Attributes.AircraftModel.Should()
            .Be(request.Attributes.AircraftModel);

        flight.CategoryLinks
            .Select(x => x.CategoryId.Value)
            .Should()
            .BeEquivalentTo(request.CategoryIds);

        flight.CategoryLinks.Should().NotContain(
            x => x.CategoryId == _domesticCategory.Id);

        flight.CategoryLinks.Should().Contain(
            x => x.CategoryId == _charterCategory.Id);

        var linksCount = await Context.FlightCategoryLinks
            .CountAsync();

        linksCount.Should().Be(2);
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseFlightNumberAlreadyTaken()
    {
        // Arrange
        var thirdFlight = FlightsTestData.ThirdTestFlight(
            _charterCategory.Id);

        await Context.Flights.AddAsync(thirdFlight);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();

        var request = CreateValidUpdateRequest() with
        {
            FlightNumber = thirdFlight.FlightNumber
        };

        // Act
        var response = await Client.PutAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);

        var flight = await Context.Flights
            .AsNoTracking()
            .FirstAsync(x => x.Id == _secondTestFlight.Id);

        flight.FlightNumber.Should()
            .Be(_secondTestFlight.FlightNumber);

        var existingThirdFlight = await Context.Flights
            .AsNoTracking()
            .FirstAsync(x => x.Id == thirdFlight.Id);

        existingThirdFlight.FlightNumber.Should()
            .Be(thirdFlight.FlightNumber);
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseTitleAlreadyTaken()
    {
        // Arrange
        var thirdFlight = FlightsTestData.ThirdTestFlight(
            _charterCategory.Id);

        await Context.Flights.AddAsync(thirdFlight);
        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();

        var request = CreateValidUpdateRequest() with
        {
            Title = thirdFlight.Title
        };

        // Act
        var response = await Client.PutAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);

        var flight = await Context.Flights
            .AsNoTracking()
            .FirstAsync(x => x.Id == _secondTestFlight.Id);

        flight.Title.Should().Be(_secondTestFlight.Title);

        flight.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseCategoryNotFound()
    {
        // Arrange
        var missingCategoryId = Guid.NewGuid();

        var request = CreateValidUpdateRequest() with
        {
            CategoryIds = new[]
            {
                _internationalCategory.Id.Value,
                missingCategoryId
            }
        };

        // Act
        var response = await Client.PutAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);

        var error = await response.Content.ReadAsStringAsync();

        error.Should().Contain(missingCategoryId.ToString());

        Context.ChangeTracker.Clear();

        var flight = await Context.Flights
            .AsNoTracking()
            .Include(x => x.CategoryLinks)
            .FirstAsync(x => x.Id == _secondTestFlight.Id);

        flight.Title.Should().Be(_secondTestFlight.Title);

        flight.Description.Should()
            .Be(_secondTestFlight.Description);

        flight.FlightNumber.Should()
            .Be(_secondTestFlight.FlightNumber);

        flight.Attributes.Terminal.Should()
            .Be(_secondTestFlight.Attributes.Terminal);

        flight.UpdatedAt.Should().BeNull();

        flight.CategoryLinks
            .Select(x => x.CategoryId.Value)
            .Should()
            .BeEquivalentTo(new[]
            {
                _internationalCategory.Id.Value,
                _domesticCategory.Id.Value
            });
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseFlightNotFound()
    {
        // Arrange
        var request = CreateValidUpdateRequest() with
        {
            Id = Guid.NewGuid()
        };

        // Act
        var response = await Client.PutAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotUpdateFlightBecauseRequestIsInvalid()
    {
        // Arrange
        var request = CreateValidUpdateRequest() with
        {
            Id = Guid.Empty,
            Title = "",
            Description = "",
            SeatsCount = 0,
            CategoryIds = Array.Empty<Guid>()
        };

        // Act
        var response = await Client.PutAsJsonAsync(
            FlightsRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();

        var flight = await Context.Flights
            .AsNoTracking()
            .FirstAsync(x => x.Id == _secondTestFlight.Id);

        flight.Title.Should().Be(_secondTestFlight.Title);

        flight.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldDeleteFlight()
    {
        // Arrange
        var flight = await Context.Flights
            .Include(x => x.Images)
            .FirstAsync(x => x.Id == _secondTestFlight.Id);

        var image = flight.AddImage("airplane.png");

        await Context.SaveChangesAsync();

        var flightId = flight.Id;
        var imageId = image.Id;

        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync(
            $"{FlightsRoute}/{flightId.Value}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NoContent);

        var flightExists = await Context.Flights
            .AnyAsync(x => x.Id == flightId);

        flightExists.Should().BeFalse();

        var linksExist = await Context.FlightCategoryLinks
            .AnyAsync(x => x.FlightId == flightId);

        linksExist.Should().BeFalse();

        var imageExists = await Context.FlightImages
            .AnyAsync(x => x.Id == imageId);

        imageExists.Should().BeFalse();

        var categoriesCount = await Context.FlightCategories
            .CountAsync();

        categoriesCount.Should().Be(3);
    }

    [Fact]
    public async Task ShouldNotDeleteFlightBecauseFlightNotFound()
    {
        // Arrange
        var flightId = Guid.NewGuid();

        // Act
        var response = await Client.DeleteAsync(
            $"{FlightsRoute}/{flightId}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotDeleteFlightBecauseIdIsEmpty()
    {
        // Arrange
        var flightId = Guid.Empty;

        // Act
        var response = await Client.DeleteAsync(
            $"{FlightsRoute}/{flightId}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();

        var flightsCount = await Context.Flights.CountAsync();

        flightsCount.Should().Be(1);
    }

    private CreateFlightDto CreateValidRequest()
        => new(
            FlightNumber: _firstTestFlight.FlightNumber,
            Destination: _firstTestFlight.Destination,
            DepartureTime: _firstTestFlight.DepartureTime,
            SeatsCount: _firstTestFlight.SeatsCount,
            Status: _firstTestFlight.Status,
            Title: _firstTestFlight.Title,
            Description: _firstTestFlight.Description,
            CategoryIds: new[]
            {
                _internationalCategory.Id.Value,
                _charterCategory.Id.Value
            },
            Attributes: new FlightAttributesDto(
                "A",
                "12",
                "Boeing 737"));

    private UpdateFlightDto CreateValidUpdateRequest()
        => new(
            FlightNumber: "UP-789",
            Destination: "Berlin",
            DepartureTime: DateTime.UtcNow.AddDays(7),
            SeatsCount: 220,
            Status: FlightStatus.Delayed,
            Title: "Updated flight title",
            Description: "Updated flight description",
            CategoryIds: new[]
            {
                _internationalCategory.Id.Value,
                _charterCategory.Id.Value
            },
            Attributes: new FlightAttributesDto(
                "C",
                "25",
                "Airbus A321"),
            Id: _secondTestFlight.Id.Value);

    public async Task InitializeAsync()
    {
        ClearTestServices();

        await Context.FlightCategories.AddRangeAsync(
            _internationalCategory,
            _domesticCategory,
            _charterCategory);

        await Context.Flights.AddAsync(_secondTestFlight);

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }

    public Task DisposeAsync()
        => CleanupAsync();
}