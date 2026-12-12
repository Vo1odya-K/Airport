using Domain.Flights;

namespace Api.Dtos;

public record FlightAttributesDto(
    string? Terminal,
    string? Gate,
    string? AircraftModel)
{
    public static FlightAttributesDto FromDomainModel(
        FlightAttributes attributes)
        => new(
            attributes.Terminal,
            attributes.Gate,
            attributes.AircraftModel);

    public FlightAttributes ToDomainModel()
        => FlightAttributes.New(
            Terminal,
            Gate,
            AircraftModel);
}