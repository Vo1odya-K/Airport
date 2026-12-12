using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Flights;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class FlightRepository(ApplicationDbContext context)
    : IFlightRepository, IFlightQueries
{
    public async Task<IReadOnlyList<Flight>> GetAll(
        CancellationToken cancellationToken)
    {
        return await context.Flights
            .AsNoTracking()
            .Include(x => x.CategoryLinks)
            .Include(x => x.Images)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Flight>> GetById(
        FlightId id,
        CancellationToken cancellationToken)
    {
        var entity = await context.Flights
            .Include(x => x.CategoryLinks)
            .Include(x => x.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        return entity ?? Option<Flight>.None;
    }

    public async Task<Option<Flight>> GetByFlightNumber(
        string flightNumber,
        CancellationToken cancellationToken)
    {
        var entity = await context.Flights
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.FlightNumber == flightNumber,
                cancellationToken);

        return entity ?? Option<Flight>.None;
    }

    public async Task<Option<Flight>> GetByTitle(
        string title,
        CancellationToken cancellationToken)
    {
        var entity = await context.Flights
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Title == title,
                cancellationToken);

        return entity ?? Option<Flight>.None;
    }

    public async Task<Flight> Add(
        Flight flight,
        CancellationToken cancellationToken)
    {
        await context.Flights.AddAsync(
            flight,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        return flight;
    }

    public async Task<Flight> Update(
        Flight flight,
        CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);

        return flight;
    }

    public async Task Delete(
        Flight flight,
        CancellationToken cancellationToken)
    {
        context.Flights.Remove(flight);

        await context.SaveChangesAsync(cancellationToken);
    }
}