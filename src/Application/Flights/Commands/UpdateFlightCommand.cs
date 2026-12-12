using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Application.Flights.Services;
using Domain.FlightCategories;
using Domain.Flights;
using LanguageExt;
using MediatR;

namespace Application.Flights.Commands;

public record UpdateFlightCommand
    : IRequest<Either<FlightException, Flight>>
{
    public required Guid FlightId { get; init; }

    public required string FlightNumber { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required string Destination { get; init; }
    public required DateTime DepartureTime { get; init; }
    public required int SeatsCount { get; init; }
    public required FlightStatus Status { get; init; }

    public required IReadOnlyList<Guid> CategoryIds { get; init; }

    public FlightAttributes Attributes { get; init; }
        = FlightAttributes.Empty();
}

public class UpdateFlightCommandHandler(
    IFlightRepository flightRepository,
    FlightValidationService validationService,
    ITransactionService transactionService)
    : IRequestHandler<
        UpdateFlightCommand,
        Either<FlightException, Flight>>
{
    public async Task<Either<FlightException, Flight>> Handle(
        UpdateFlightCommand request,
        CancellationToken cancellationToken)
    {
        var flightId = new FlightId(request.FlightId);

        try
        {
            return await transactionService
                .Execute<FlightException, Flight>(
                    () => UpdateFlight(
                        flightId,
                        request,
                        cancellationToken),
                    cancellationToken);
        }
        catch (Exception exception)
            when (exception is not OperationCanceledException)
        {
            return new FlightUnhandledException(
                flightId,
                exception);
        }
    }

    private async Task<Either<FlightException, Flight>> UpdateFlight(
        FlightId flightId,
        UpdateFlightCommand request,
        CancellationToken cancellationToken)
    {
        var existingFlight = await flightRepository.GetById(
            flightId,
            cancellationToken);

        return await existingFlight
            .Match<Task<Either<FlightException, Flight>>>(
                flight => ValidateAndUpdate(
                    flight,
                    request,
                    cancellationToken),
                () => Task.FromResult<Either<FlightException, Flight>>(
                    new FlightNotFoundException(flightId)));
    }

    private async Task<Either<FlightException, Flight>>
        ValidateAndUpdate(
            Flight flight,
            UpdateFlightCommand request,
            CancellationToken cancellationToken)
    {
        var categoryIds = request.CategoryIds
            .Select(id => new FlightCategoryId(id))
            .Distinct()
            .ToList();

        return await validationService
            .CheckFlightNumber(
                flight.Id,
                request.FlightNumber,
                cancellationToken)
            .BindAsync(_ => validationService.CheckTitle(
                flight.Id,
                request.Title,
                cancellationToken))
            .BindAsync(_ => validationService.CheckCategories(
                flight.Id,
                categoryIds,
                cancellationToken))
            .BindAsync(_ => UpdateEntity(
                flight,
                request,
                categoryIds,
                cancellationToken));
    }

    private async Task<Either<FlightException, Flight>> UpdateEntity(
        Flight flight,
        UpdateFlightCommand request,
        IReadOnlyList<FlightCategoryId> categoryIds,
        CancellationToken cancellationToken)
    {
        flight.UpdateDetails(
            request.FlightNumber,
            request.Title,
            request.Description,
            request.Destination,
            request.DepartureTime,
            request.SeatsCount,
            request.Status,
            request.Attributes);

        flight.SyncCategories(categoryIds);

        return await flightRepository.Update(
            flight,
            cancellationToken);
    }
}