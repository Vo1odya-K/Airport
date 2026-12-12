using System.Reflection;
using Domain.FlightCategories;
using Domain.FlightCategoryLinks;
using Domain.FlightImages;
using Domain.Flights;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Flight> Flights { get; init; }

    public DbSet<FlightCategory> FlightCategories { get; init; }

    public DbSet<FlightCategoryLink> FlightCategoryLinks { get; init; }

    public DbSet<FlightImage> FlightImages { get; init; }

    protected override void ConfigureConventions(
        ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<DateTimeUtcConverter>();

        base.ConfigureConventions(configurationBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}