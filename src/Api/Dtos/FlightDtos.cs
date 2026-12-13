using Domain.Flights;

namespace Api.Dtos;

public record FlightDto(
    Guid Id,
    string FlightNumber,
    string Title,
    string Description,
    string Destination,
    DateTime DepartureTime,
    int SeatsCount,
    FlightStatus Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<Guid> CategoryIds,
    FlightAttributesDto Attributes,
    IReadOnlyList<FlightCategoryDto> Categories,
    IReadOnlyList<FlightImageDto> Images)
{
    public static FlightDto FromDomainModel(Flight flight)
        => FromDomainModel(
            flight,
            Array.Empty<FlightCategoryDto>());

    public static FlightDto FromDomainModel(
        Flight flight,
        IReadOnlyList<FlightCategoryDto> categories)
        => new(
            flight.Id.Value,
            flight.FlightNumber,
            flight.Title,
            flight.Description,
            flight.Destination,
            flight.DepartureTime,
            flight.SeatsCount,
            flight.Status,
            flight.CreatedAt,
            flight.UpdatedAt,
            flight.CategoryLinks
                .Select(x => x.CategoryId.Value)
                .ToList(),
            FlightAttributesDto.FromDomainModel(
                flight.Attributes),
            categories,
            flight.Images
                .Select(FlightImageDto.FromDomainModel)
                .ToList());
}

public record CreateFlightDto(
    string FlightNumber,
    string Destination,
    DateTime DepartureTime,
    int SeatsCount,
    FlightStatus Status,
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    FlightAttributesDto? Attributes = null);

public record UpdateFlightDto(
    string FlightNumber,
    string Destination,
    DateTime DepartureTime,
    int SeatsCount,
    FlightStatus Status,
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    FlightAttributesDto? Attributes = null,
    Guid Id = default);