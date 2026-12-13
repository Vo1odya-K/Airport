using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Application.Flights.Services;
using Domain.FlightCategories;
using Domain.Flights;
using LanguageExt;
using MediatR;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Flights.Commands;

public record CreateFlightCommand
    : IRequest<Either<FlightException, Flight>>
{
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

public class CreateFlightCommandHandler(
    IFlightRepository flightRepository,
    FlightValidationService validationService,
    INotificationService notificationService,
    ILogger<CreateFlightCommandHandler> logger)
    : IRequestHandler<CreateFlightCommand, Either<FlightException, Flight>>
{
    public async Task<Either<FlightException, Flight>> Handle(
        CreateFlightCommand request,
        CancellationToken cancellationToken)
    {
        var flightId = FlightId.New();

        var categoryIds = request.CategoryIds
            .Select(id => new FlightCategoryId(id))
            .Distinct()
            .ToList();

        try
        {
            return await validationService
                .CheckFlightNumber(
                    flightId,
                    request.FlightNumber,
                    cancellationToken)
                .BindAsync(_ => validationService.CheckTitle(
                    flightId,
                    request.Title,
                    cancellationToken))
                .BindAsync(_ => validationService.CheckCategories(
                    flightId,
                    categoryIds,
                    cancellationToken))
                .BindAsync(_ => CreateEntity(
                    flightId,
                    request,
                    categoryIds,
                    cancellationToken));
        }
        catch (Exception exception)
            when (exception is not OperationCanceledException)
        {
            return new FlightUnhandledException(
                flightId,
                exception);
        }
    }

    private async Task<Either<FlightException, Flight>> CreateEntity(
        FlightId flightId,
        CreateFlightCommand request,
        IReadOnlyList<FlightCategoryId> categoryIds,
        CancellationToken cancellationToken)
    {
        var flight = Flight.New(
            flightId,
            request.FlightNumber,
            request.Title,
            request.Description,
            request.Destination,
            request.DepartureTime,
            request.SeatsCount,
            request.Status,
            request.Attributes,
            categoryIds);

        var createdFlight = await flightRepository.Add(
            flight,
            cancellationToken);

        try
        {
            await notificationService.NotifyFlightCreated(
                createdFlight,
                cancellationToken);
        }
        catch (Exception exception)
            when (exception is not OperationCanceledException)
        {
            logger.LogWarning(
                exception,
                "Failed to send notification for flight {FlightId}",
                createdFlight.Id.Value);
        }

        return createdFlight;
    }
}