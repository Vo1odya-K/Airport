using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.Flights;
using LanguageExt;
using MediatR;

namespace Application.Flights.Commands;

public record DeleteFlightCommand
    : IRequest<Either<FlightException, Flight>>
{
    public required Guid FlightId { get; init; }
}

public class DeleteFlightCommandHandler(
    IFlightRepository flightRepository)
    : IRequestHandler<
        DeleteFlightCommand,
        Either<FlightException, Flight>>
{
    public async Task<Either<FlightException, Flight>> Handle(
        DeleteFlightCommand request,
        CancellationToken cancellationToken)
    {
        var flightId = new FlightId(request.FlightId);

        try
        {
            var flight = await flightRepository.GetById(
                flightId,
                cancellationToken);

            return await flight
                .Match<Task<Either<FlightException, Flight>>>(
                    entity => DeleteEntity(
                        entity,
                        cancellationToken),
                    () => Task.FromResult<
                        Either<FlightException, Flight>>(
                        new FlightNotFoundException(flightId)));
        }
        catch (Exception exception)
            when (exception is not OperationCanceledException)
        {
            return new FlightUnhandledException(
                flightId,
                exception);
        }
    }

    private async Task<Either<FlightException, Flight>> DeleteEntity(
        Flight flight,
        CancellationToken cancellationToken)
    {
        await flightRepository.Delete(
            flight,
            cancellationToken);

        return flight;
    }
}