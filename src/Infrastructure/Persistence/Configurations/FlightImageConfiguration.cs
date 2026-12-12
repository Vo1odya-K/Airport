using Domain.FlightImages;
using Domain.Flights;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class FlightImageConfiguration
    : IEntityTypeConfiguration<FlightImage>
{
    public void Configure(EntityTypeBuilder<FlightImage> builder)
    {
        builder.ToTable("flight_images");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasConversion(
                x => x.Value,
                x => new FlightImageId(x));

        builder.Property(x => x.OriginalName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.FlightId)
            .HasConversion(
                x => x.Value,
                x => new FlightId(x));

        builder.HasOne<Flight>()
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.FlightId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}