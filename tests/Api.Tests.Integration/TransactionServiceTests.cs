using Domain.FlightCategories;
using FluentAssertions;
using Infrastructure.Persistence.Services;
using LanguageExt;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.FlightCategories;
using Xunit;

namespace Api.Tests.Integration;

public class TransactionServiceTests(
    IntegrationTestWebFactory factory)
    : BaseIntegrationTest(factory), IAsyncLifetime
{
    [Fact]
    public async Task ShouldCommitTransactionWhenResultIsRight()
    {
        // Arrange
        var transactionService =
            new TransactionService(Context);

        var category = FlightCategoriesTestData.International();

        // Act
        var result = await transactionService
            .Execute<string, FlightCategory>(
                async () =>
                {
                    await Context.FlightCategories
                        .AddAsync(category);

                    await Context.SaveChangesAsync();

                    return category;
                },
                CancellationToken.None);

        // Assert
        result.IsRight.Should().BeTrue();

        Context.ChangeTracker.Clear();

        var categoryExists = await Context.FlightCategories
            .AnyAsync(x => x.Id == category.Id);

        categoryExists.Should().BeTrue();

        var categoriesCount = await Context.FlightCategories
            .CountAsync();

        categoriesCount.Should().Be(1);
    }

    [Fact]
    public async Task ShouldRollbackTransactionWhenResultIsLeft()
    {
        // Arrange
        var transactionService =
            new TransactionService(Context);

        var category = FlightCategoriesTestData.International();

        const string error = "Operation failed.";

        // Act
        var result = await transactionService
            .Execute<string, FlightCategory>(
                async () =>
                {
                    await Context.FlightCategories
                        .AddAsync(category);

                    await Context.SaveChangesAsync();

                    return Prelude.Left<string, FlightCategory>(
                        error);
                },
                CancellationToken.None);

        // Assert
        result.IsLeft.Should().BeTrue();

        Context.ChangeTracker.Clear();

        var categoryExists = await Context.FlightCategories
            .AnyAsync(x => x.Id == category.Id);

        categoryExists.Should().BeFalse();

        var categoriesCount = await Context.FlightCategories
            .CountAsync();

        categoriesCount.Should().Be(0);
    }

    [Fact]
    public async Task ShouldRollbackTransactionWhenExceptionOccurs()
    {
        // Arrange
        var transactionService =
            new TransactionService(Context);

        var category = FlightCategoriesTestData.International();

        const string errorMessage = "Unexpected error.";

        // Act
        Func<Task> action = async () =>
        {
            await transactionService
                .Execute<string, FlightCategory>(
                    async () =>
                    {
                        await Context.FlightCategories
                            .AddAsync(category);

                        await Context.SaveChangesAsync();

                        throw new InvalidOperationException(
                            errorMessage);
                    },
                    CancellationToken.None);
        };

        // Assert
        await action.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage(errorMessage);

        Context.ChangeTracker.Clear();

        var categoryExists = await Context.FlightCategories
            .AnyAsync(x => x.Id == category.Id);

        categoryExists.Should().BeFalse();

        var categoriesCount = await Context.FlightCategories
            .CountAsync();

        categoriesCount.Should().Be(0);
    }

    public Task InitializeAsync()
    {
        ClearTestServices();

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
        => CleanupAsync();
}