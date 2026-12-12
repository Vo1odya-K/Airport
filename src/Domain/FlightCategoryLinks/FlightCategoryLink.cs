using Domain.FlightCategories;
using Domain.Flights;

namespace Domain.FlightCategoryLinks;

public class FlightCategoryLink
{
    public FlightId FlightId { get; private set; }
    public FlightCategoryId CategoryId { get; private set; }

    private FlightCategoryLink(
        FlightId flightId,
        FlightCategoryId categoryId)
    {
        FlightId = flightId;
        CategoryId = categoryId;
    }

    public static FlightCategoryLink New(
        FlightId flightId,
        FlightCategoryId categoryId)
        => new(flightId, categoryId);
}