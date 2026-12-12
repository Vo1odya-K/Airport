using Domain.FlightCategories;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IFlightCategoryRepository
{
    Task<Option<FlightCategory>> GetByName(
        string name,
        CancellationToken cancellationToken);

    Task<FlightCategory> Add(
        FlightCategory category,
        CancellationToken cancellationToken);
}