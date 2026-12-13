using Domain.FlightCategories;
using Domain.Flights;

namespace Tests.Data.Flights;

public static class FlightsTestData
{
    private static readonly string LongDestination = new('A', 200);

    public static Flight FirstTestFlight(
        params FlightCategoryId[] categoryIds)
        => Flight.New(
            FlightId.New(),
            "AB-123",
            "First test flight",
            "First international passenger flight",
            LongDestination,
            DateTime.UtcNow.AddDays(1),
            150,
            FlightStatus.Scheduled,
            FlightAttributes.New(
                "A",
                "12",
                "Boeing 737"),
            categoryIds);

    public static Flight SecondTestFlight(
        params FlightCategoryId[] categoryIds)
        => Flight.New(
            FlightId.New(),
            "CD-456",
            "Second test flight",
            "Second international passenger flight",
            LongDestination,
            DateTime.UtcNow.AddDays(2),
            100,
            FlightStatus.Delayed,
            FlightAttributes.New(
                "B",
                "15",
                "Airbus A320"),
            categoryIds);

    public static Flight ThirdTestFlight(
        params FlightCategoryId[] categoryIds)
        => Flight.New(
            FlightId.New(),
            "EF-789",
            "Third test flight",
            "Third international passenger flight",
            LongDestination,
            DateTime.UtcNow.AddDays(3),
            200,
            FlightStatus.Boarding,
            FlightAttributes.New(
                "C",
                "21",
                "Airbus A321"),
            categoryIds);
}