using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.FlightCategories;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.FlightCategories;
using Xunit;

namespace Api.Tests.Integration;

public class FlightCategoriesControllerTests(
    IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
    private readonly FlightCategory _internationalCategory =
        FlightCategoriesTestData.International();

    private readonly FlightCategory _domesticCategory =
        FlightCategoriesTestData.Domestic();

    private const string CategoriesRoute = "flight-categories";

    [Fact]
    public async Task ShouldCreateFlightCategory()
    {
        // Arrange
        var request = new CreateFlightCategoryDto("Charter");

        // Act
        var response = await Client.PostAsJsonAsync(
            CategoriesRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Created);

        var result = await response.Content
            .ReadFromJsonAsync<FlightCategoryDto>();

        result.Should().NotBeNull();
        result!.Id.Should().NotBeEmpty();
        result.Name.Should().Be(request.Name);

        var category = await Context.FlightCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == new FlightCategoryId(result.Id));

        category.Should().NotBeNull();
        category!.Name.Should().Be(request.Name);
        category.CreatedAt.Should().BeCloseTo(
            DateTime.UtcNow,
            TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task ShouldNotCreateCategoryBecauseNameAlreadyExists()
    {
        // Arrange
        var request = new CreateFlightCategoryDto(
            _internationalCategory.Name);

        // Act
        var response = await Client.PostAsJsonAsync(
            CategoriesRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.Conflict);

        var categoriesCount = await Context.FlightCategories
            .CountAsync();

        categoriesCount.Should().Be(2);
    }

    [Fact]
    public async Task ShouldNotCreateCategoryBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateFlightCategoryDto("");

        // Act
        var response = await Client.PostAsJsonAsync(
            CategoriesRoute,
            request);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();

        var categoriesCount = await Context.FlightCategories
            .CountAsync();

        categoriesCount.Should().Be(2);
    }

    [Fact]
    public async Task ShouldGetExistingFlightCategory()
    {
        // Arrange
        var categoryId = _internationalCategory.Id.Value;

        // Act
        var response = await Client.GetAsync(
            $"{CategoriesRoute}/{categoryId}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var result = await response.Content
            .ReadFromJsonAsync<FlightCategoryDto>();

        result.Should().NotBeNull();

        result!.Id.Should().Be(categoryId);

        result.Name.Should()
            .Be(_internationalCategory.Name);

        result.CreatedAt.Should().BeCloseTo(
            _internationalCategory.CreatedAt,
            TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task ShouldNotGetCategoryBecauseItDoesNotExist()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync(
            $"{CategoriesRoute}/{categoryId}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldGetAllFlightCategories()
    {
        // Act
        var response = await Client.GetAsync(
            CategoriesRoute);

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.OK);

        var categories = await response.Content
            .ReadFromJsonAsync<List<FlightCategoryDto>>();

        categories.Should().NotBeNull();

        categories!.Should().HaveCount(2);

        categories.Select(x => x.Id)
            .Should()
            .BeEquivalentTo(new[]
            {
                _internationalCategory.Id.Value,
                _domesticCategory.Id.Value
            });

        categories.Select(x => x.Name)
            .Should()
            .BeEquivalentTo(new[]
            {
                _internationalCategory.Name,
                _domesticCategory.Name
            });
    }

    [Fact]
    public async Task ShouldNotGetCategoryBecauseIdIsEmpty()
    {
        // Arrange
        var categoryId = Guid.Empty;

        // Act
        var response = await Client.GetAsync(
            $"{CategoriesRoute}/{categoryId}");

        // Assert
        response.StatusCode.Should()
            .Be(HttpStatusCode.BadRequest);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        problem.Should().NotBeNull();
        problem!.Errors.Should().NotBeEmpty();
    }

    public async Task InitializeAsync()
    {
        ClearTestServices();

        await Context.FlightCategories.AddRangeAsync(
            _internationalCategory,
            _domesticCategory);

        await Context.SaveChangesAsync();

        Context.ChangeTracker.Clear();
    }

    public Task DisposeAsync()
        => CleanupAsync();
}