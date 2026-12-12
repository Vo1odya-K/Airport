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

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(x => x.Title)
            .IsUnique();

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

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
            .HasDefaultValueSql("now()");

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.OwnsOne(x => x.Attributes, attributes =>
        {
            attributes.ToJson("attributes");

            attributes.Property(x => x.Terminal)
                .HasMaxLength(50);

            attributes.Property(x => x.Gate)
                .HasMaxLength(50);

            attributes.Property(x => x.AircraftModel)
                .HasMaxLength(100);
        });

        builder.Navigation(x => x.Attributes)
            .IsRequired();

        builder.Navigation(x => x.CategoryLinks)
            .HasField("_categoryLinks")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(x => x.Images)
            .HasField("_images")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}