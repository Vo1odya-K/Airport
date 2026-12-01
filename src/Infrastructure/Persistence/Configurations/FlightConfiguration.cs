using Domain.Flights;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.ToTable("flights");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .HasConversion(x => x.Value, x => new FlightId(x));

        builder.Property(x => x.FlightNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.FlightNumber)
            .IsUnique();

        builder.Property(x => x.Destination)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.DepartureTime)
            .IsRequired();

        builder.Property(x => x.SeatsCount)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("timezone('utc', now())");
    }
}