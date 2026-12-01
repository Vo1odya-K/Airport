using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using LanguageExt;
using MediatR;

namespace Application.Flights.Commands;

public record DeleteFlightCommand : IRequest<Either<FlightException, Flight>>
{
    public required Guid FlightId { get; init; }
}

public class DeleteFlightCommandHandler(IFlightRepository flightRepository)
    : IRequestHandler<DeleteFlightCommand, Either<FlightException, Flight>>
{
    public async Task<Either<FlightException, Flight>> Handle(
        DeleteFlightCommand request,
        CancellationToken cancellationToken)
    {
        var flightId = new FlightId(request.FlightId);
        var flight = await flightRepository.GetById(flightId, cancellationToken);

        return await flight.MatchAsync(
            f => DeleteEntity(f, cancellationToken),
            () => new FlightNotFoundException(flightId));
    }

    private async Task<Either<FlightException, Flight>> DeleteEntity(
        Flight flight,
        CancellationToken cancellationToken)
    {
        try
        {
            await flightRepository.Delete(flight, cancellationToken);
            return flight;
        }
        catch (Exception exception)
        {
            return new FlightUnhandledException(flight.Id, exception);
        }
    }
}