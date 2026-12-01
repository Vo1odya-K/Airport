using Domain.Flights;

namespace Api.Dtos;

public record FlightDto(
    Guid Id,
    string FlightNumber,
    string Destination,
    DateTime DepartureTime,
    int SeatsCount,
    FlightStatus Status,
    DateTime CreatedAt)
{
    public static FlightDto FromDomainModel(Flight flight)
        => new(
            flight.Id.Value,
            flight.FlightNumber,
            flight.Destination,
            flight.DepartureTime,
            flight.SeatsCount,
            flight.Status,
            flight.CreatedAt);
}

public record CreateFlightDto(
    string FlightNumber,
    string Destination,
    DateTime DepartureTime,
    int SeatsCount,
    FlightStatus Status);

public record UpdateFlightDto(
    string FlightNumber,
    string Destination,
    DateTime DepartureTime,
    int SeatsCount,
    FlightStatus Status);