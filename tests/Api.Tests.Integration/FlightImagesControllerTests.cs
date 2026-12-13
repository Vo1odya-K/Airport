using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.FlightCategories;
using Domain.FlightImages;
using Domain.Flights;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.FlightCategories;
using Tests.Data.Flights;
using Xunit;

namespace Api.Tests.Integration;

public class FlightImagesControllerTests
    : BaseIntegrationTest, IAsyncLifetime
{
    private readonly FlightCategory _category =
        FlightCategoriesTestData.International();

    private readonly Flight _flight;

    private const string FlightsRoute = "flights";

    private static readonly byte[] ImageContent =
        Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jR1sAAAAASUVORK5CYII=");

    public FlightImagesControllerTests(
        IntegrationTestWebFactory factory)
        : base(factory)
    {
        _flight = FlightsTestData.FirstTestFlight(
            _category.Id);
    }

    [Fact]
    public async Task ShouldUploadFlightImage()
    {
        // Arrange
        const string fileName = "airplane.png";

        using var request = CreateImageRequest(
            fileName,
            ImageContent);

        // Act
        var response = await Client.PostAsync(
            $"{FlightsRoute}/{_flight.Id.Value}/images",
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Created);

        var result = await response.Content
            .ReadFromJsonAsync<FlightImageDto>();

        result.Should().NotBeNull();

        result!.Id.Should().NotBeEmpty();

        result.OriginalName.Should().Be(fileName);

        result.FlightId.Should().Be(_flight.Id.Value);

        var image = await Context.FlightImages
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == new FlightImageId(result.Id));

        image.Should().NotBeNull();

        image!.OriginalName.Should().Be(fileName);

        image.FlightId.Should().Be(_flight.Id);

        var expectedPath =
            $"{_flight.Id.Value}/{result.Id}.png";

        FileStorage.Files.Should()
            .ContainKey(expectedPath);

        FileStorage.Files[expectedPath]
            .Should()
            .Equal(ImageContent);

        var imagesCount = await Context.FlightImages
            .CountAsync();

        imagesCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldNotUploadImageBecauseFlightNotFound()
    {
        // Arrange
        var flightId = Guid.NewGuid();

        using var request = CreateImageRequest(
            "airplane.png",
            ImageContent);

        // Act
        var response = await Client.PostAsync(
            $"{FlightsRoute}/{flightId}/images",
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);

        var imagesCount = await Context.FlightImages
            .CountAsync();

        imagesCount.Should().Be(0);

        FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotUploadImageBecauseExtensionIsInvalid()
    {
        // Arrange
        using var request = CreateImageRequest(
            "document.txt",
            ImageContent,
            "text/plain");

        // Act
        var response = await Client.PostAsync(
            $"{FlightsRoute}/{_flight.Id.Value}/images",
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();

        problem!.Errors.Should().NotBeEmpty();

        var imagesCount = await Context.FlightImages
            .CountAsync();

        imagesCount.Should().Be(0);

        FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotUploadImageBecauseFileIsEmpty()
    {
        // Arrange
        using var request = CreateImageRequest(
            "empty.png",
            Array.Empty<byte>());

        // Act
        var response = await Client.PostAsync(
            $"{FlightsRoute}/{_flight.Id.Value}/images",
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();

        problem!.Errors.Should().NotBeEmpty();

        var imagesCount = await Context.FlightImages
            .CountAsync();

        imagesCount.Should().Be(0);

        FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotUploadImageBecauseFlightIdIsEmpty()
    {
        // Arrange
        var flightId = Guid.Empty;

        using var request = CreateImageRequest(
            "airplane.png",
            ImageContent);

        // Act
        var response = await Client.PostAsync(
            $"{FlightsRoute}/{flightId}/images",
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();

        problem!.Errors.Should().NotBeEmpty();

        var imagesCount = await Context.FlightImages
            .CountAsync();

        imagesCount.Should().Be(0);

        FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldUploadMultipleFlightImages()
    {
        // Arrange
        using var firstRequest = CreateImageRequest(
            "airplane.png",
            ImageContent);

        using var secondRequest = CreateImageRequest(
            "airport.png",
            ImageContent);

        var route =
            $"{FlightsRoute}/{_flight.Id.Value}/images";

        // Act
        var firstResponse = await Client.PostAsync(
            route,
            firstRequest);

        var secondResponse = await Client.PostAsync(
            route,
            secondRequest);

        // Assert
        firstResponse.StatusCode.Should()
            .Be(HttpStatusCode.Created);

        secondResponse.StatusCode.Should()
            .Be(HttpStatusCode.Created);

        var firstImage = await firstResponse.Content
            .ReadFromJsonAsync<FlightImageDto>();

        var secondImage = await secondResponse.Content
            .ReadFromJsonAsync<FlightImageDto>();

        firstImage.Should().NotBeNull();

        secondImage.Should().NotBeNull();

        firstImage!.Id.Should()
            .NotBe(secondImage!.Id);

        var images = await Context.FlightImages
            .AsNoTracking()
            .Where(x => x.FlightId == _flight.Id)
            .ToListAsync();

        images.Should().HaveCount(2);

        images.Select(x => x.OriginalName)
            .Should()
            .BeEquivalentTo(new[]
            {
                "airplane.png",
                "airport.png"
            });

        FileStorage.Files.Should().HaveCount(2);

        FileStorage.Files.Should().ContainKey(
            $"{_flight.Id.Value}/{firstImage.Id}.png");

        FileStorage.Files.Should().ContainKey(
            $"{_flight.Id.Value}/{secondImage.Id}.png");
    }

    [Fact]
    public async Task ShouldGetFlightWithImages()
    {
        // Arrange
        var flight = await Context.Flights
            .Include(x => x.Images)
            .FirstAsync(x => x.Id == _flight.Id);

        var firstImage = flight.AddImage("airplane.png");

        var secondImage = flight.AddImage("airport.png");

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.GetAsync(
            $"{FlightsRoute}/{_flight.Id.Value}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var result = await response.Content
            .ReadFromJsonAsync<FlightDto>();

        result.Should().NotBeNull();

        result!.Images.Should().HaveCount(2);

        result.Images.Select(x => x.Id)
            .Should()
            .BeEquivalentTo(new[]
            {
                firstImage.Id.Value,
                secondImage.Id.Value
            });

        result.Images.Select(x => x.OriginalName)
            .Should()
            .BeEquivalentTo(new[]
            {
                firstImage.OriginalName,
                secondImage.OriginalName
            });

        result.Images.Should().OnlyContain(
            x => x.FlightId == _flight.Id.Value);
    }

    private static MultipartFormDataContent CreateImageRequest(
        string fileName,
        byte[] content,
        string contentType = "image/png")
    {
        var request = new MultipartFormDataContent();

        var fileContent = new ByteArrayContent(content);

        fileContent.Headers.ContentType =
            new MediaTypeHeaderValue(contentType);

        request.Add(
            fileContent,
            "file",
            fileName);

        return request;
    }

    public async Task InitializeAsync()
    {
        ClearTestServices();

        await Context.FlightCategories.AddAsync(
            _category);

        await Context.Flights.AddAsync(_flight);

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }

    public Task DisposeAsync()
        => CleanupAsync();
}