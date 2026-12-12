using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.FlightCategories;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class FlightCategoryRepository(
    ApplicationDbContext context)
    : IFlightCategoryRepository, IFlightCategoryQueries
{
    public async Task<IReadOnlyList<FlightCategory>> GetAll(
        CancellationToken cancellationToken)
    {
        return await context.FlightCategories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }
    
    public async Task<Option<FlightCategory>> GetById(
        FlightCategoryId id,
        CancellationToken cancellationToken)
    {
        var entity = await context.FlightCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        return entity ?? Option<FlightCategory>.None;
    }

    public async Task<Option<FlightCategory>> GetByName(
        string name,
        CancellationToken cancellationToken)
    {
        var entity = await context.FlightCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Name == name,
                cancellationToken);

        return entity ?? Option<FlightCategory>.None;
    }

    public async Task<IReadOnlyList<FlightCategory>> GetByIds(
        IEnumerable<FlightCategoryId> ids,
        CancellationToken cancellationToken)
    {
        var categoryIds = ids.Distinct().ToList();

        return await context.FlightCategories
            .AsNoTracking()
            .Where(x => categoryIds.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<FlightCategory> Add(
        FlightCategory category,
        CancellationToken cancellationToken)
    {
        await context.FlightCategories.AddAsync(
            category,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return category;
    }
}