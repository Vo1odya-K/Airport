using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Flights.Commands;

public record UpdateFlightCommand : IRequest<Either<FlightException, Flight>>
{
    public required Guid FlightId { get; init; }
    public required string FlightNumber { get; init; }
    public required string Destination { get; init; }
    public required DateTime DepartureTime { get; init; }
    public required int SeatsCount { get; init; }
    public required FlightStatus Status { get; init; }
}

public class UpdateFlightCommandHandler(IFlightRepository flightRepository)
    : IRequestHandler<UpdateFlightCommand, Either<FlightException, Flight>>
{
    public async Task<Either<FlightException, Flight>> Handle(
        UpdateFlightCommand request,
        CancellationToken cancellationToken)
    {
        var flightId = new FlightId(request.FlightId);
        var flight = await flightRepository.GetById(flightId, cancellationToken);

        return await flight.MatchAsync(
            f => CheckDuplicates(f.Id, request.FlightNumber, cancellationToken)
                .BindAsync(_ => UpdateEntity(f, request, cancellationToken)),
            () => new FlightNotFoundException(flightId));
    }

    private async Task<Either<FlightException, Unit>> CheckDuplicates(
        FlightId currentFlightId,
        string flightNumber,
        CancellationToken cancellationToken)
    {
        var flight = await flightRepository.GetByFlightNumber(flightNumber, cancellationToken);

        return flight.Match<Either<FlightException, Unit>>(
            f => f.Id == currentFlightId
                ? Unit.Default
                : new FlightAlreadyExistsException(f.Id, flightNumber),
            () => Unit.Default);
    }

    private async Task<Either<FlightException, Flight>> UpdateEntity(
        Flight flight,
        UpdateFlightCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            flight.UpdateDetails(
                request.FlightNumber,
                request.Destination,
                request.DepartureTime,
                request.SeatsCount,
                request.Status);

            return await flightRepository.Update(flight, cancellationToken);
        }
        catch (Exception exception)
        {
            return new FlightUnhandledException(flight.Id, exception);
        }
    }
}