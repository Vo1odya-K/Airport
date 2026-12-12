using Domain.FlightCategories;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IFlightCategoryQueries
{
    Task<IReadOnlyList<FlightCategory>> GetAll(
        CancellationToken cancellationToken);

    Task<Option<FlightCategory>> GetById(
        FlightCategoryId id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<FlightCategory>> GetByIds(
        IEnumerable<FlightCategoryId> ids,
        CancellationToken cancellationToken);
}