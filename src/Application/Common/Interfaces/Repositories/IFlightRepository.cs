using Domain.Flights;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IFlightRepository
{
    Task<Option<Flight>> GetById(
        FlightId id,
        CancellationToken cancellationToken);

    Task<Option<Flight>> GetByFlightNumber(
        string flightNumber,
        CancellationToken cancellationToken);

    Task<Option<Flight>> GetByTitle(
        string title,
        CancellationToken cancellationToken);

    Task<Flight> Add(
        Flight flight,
        CancellationToken cancellationToken);

    Task<Flight> Update(
        Flight flight,
        CancellationToken cancellationToken);

    Task Delete(
        Flight flight,
        CancellationToken cancellationToken);
}