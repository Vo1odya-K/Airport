using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Flights.Exceptions;
using Domain.FlightCategories;
using Domain.Flights;
using LanguageExt;

namespace Application.Flights.Services;

public class FlightValidationService(
    IFlightRepository flightRepository,
    IFlightCategoryQueries categoryQueries)
{
    public async Task<Either<FlightException, Unit>>
        CheckFlightNumber(
            FlightId currentFlightId,
            string flightNumber,
            CancellationToken cancellationToken)
    {
        var existing = await flightRepository.GetByFlightNumber(
            flightNumber,
            cancellationToken);

        return existing.Match<Either<FlightException, Unit>>(
            flight => flight.Id == currentFlightId
                ? Unit.Default
                : new FlightAlreadyExistsException(
                    flight.Id,
                    flightNumber),
            () => Unit.Default);
    }

    public async Task<Either<FlightException, Unit>>
        CheckTitle(
            FlightId currentFlightId,
            string title,
            CancellationToken cancellationToken)
    {
        var existing = await flightRepository.GetByTitle(
            title,
            cancellationToken);

        return existing.Match<Either<FlightException, Unit>>(
            flight => flight.Id == currentFlightId
                ? Unit.Default
                : new FlightTitleAlreadyExistsException(
                    flight.Id,
                    title),
            () => Unit.Default);
    }

    public async Task<Either<FlightException, Unit>>
        CheckCategories(
            FlightId flightId,
            IEnumerable<FlightCategoryId> categoryIds,
            CancellationToken cancellationToken)
    {
        var requestedIds = categoryIds
            .Distinct()
            .ToList();

        var categories = await categoryQueries.GetByIds(
            requestedIds,
            cancellationToken);

        var existingIds = categories
            .Select(x => x.Id)
            .ToHashSet();

        var missingIds = requestedIds
            .Where(id => !existingIds.Contains(id))
            .ToList();

        return missingIds.Count == 0
            ? Unit.Default
            : new FlightCategoriesNotFoundException(
                flightId,
                missingIds);
    }
}