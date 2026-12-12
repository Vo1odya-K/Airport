using Domain.FlightCategories;
using Domain.FlightCategoryLinks;
using Domain.Flights;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class FlightCategoryLinkConfiguration
    : IEntityTypeConfiguration<FlightCategoryLink>
{
    public void Configure(EntityTypeBuilder<FlightCategoryLink> builder)
    {
        builder.ToTable("flight_category_links");

        builder.HasKey(x => new
        {
            x.FlightId,
            x.CategoryId
        });

        builder.Property(x => x.FlightId)
            .HasConversion(
                x => x.Value,
                x => new FlightId(x));

        builder.Property(x => x.CategoryId)
            .HasConversion(
                x => x.Value,
                x => new FlightCategoryId(x));

        builder.HasOne<Flight>()
            .WithMany(x => x.CategoryLinks)
            .HasForeignKey(x => x.FlightId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<FlightCategory>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}