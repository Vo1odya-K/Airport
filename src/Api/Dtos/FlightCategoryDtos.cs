using Domain.FlightCategories;

namespace Api.Dtos;

public record FlightCategoryDto(
    Guid Id,
    string Name,
    DateTime CreatedAt)
{
    public static FlightCategoryDto FromDomainModel(
        FlightCategory category)
        => new(
            category.Id.Value,
            category.Name,
            category.CreatedAt);
}

public record CreateFlightCategoryDto(
    string Name);