using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using LanguageExt;
using MediatR;

namespace Application.Flights.Commands;

public record CreateFlightCommand : IRequest<Either<FlightException, Flight>>
{
    public required string FlightNumber { get; init; }
    public required string Destination { get; init; }
    public required DateTime DepartureTime { get; init; }
    public required int SeatsCount { get; init; }
    public required FlightStatus Status { get; init; }
}

public class CreateFlightCommandHandler(IFlightRepository flightRepository)
    : IRequestHandler<CreateFlightCommand, Either<FlightException, Flight>>
{
    public async Task<Either<FlightException, Flight>> Handle(
        CreateFlightCommand request,
        CancellationToken cancellationToken)
    {
        var existingFlight = await flightRepository.GetByFlightNumber(request.FlightNumber, cancellationToken);

        return await existingFlight.MatchAsync(
            f => new FlightAlreadyExistsException(f.Id, request.FlightNumber),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<FlightException, Flight>> CreateEntity(
        CreateFlightCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var flight = Flight.New(
                FlightId.New(),
                request.FlightNumber,
                request.Destination,
                request.DepartureTime,
                request.SeatsCount,
                request.Status);

            return await flightRepository.Add(flight, cancellationToken);
        }
        catch (Exception exception)
        {
            return new FlightUnhandledException(FlightId.Empty(), exception);
        }
    }
}