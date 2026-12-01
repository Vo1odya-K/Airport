using Domain.Flights;

namespace Tests.Data.Flights;

public static class FlightsTestData
{
    private static readonly string LongDestination = new('A', 200);

    public static Flight FirstTestFlight() => Flight.New(FlightId.New(), "AB-123", LongDestination, DateTime.UtcNow.AddDays(1), 150, FlightStatus.Scheduled);
    public static Flight SecondTestFlight() => Flight.New(FlightId.New(), "CD-456", LongDestination, DateTime.UtcNow.AddDays(2), 100, FlightStatus.Delayed);
    public static Flight ThirdTestFlight() => Flight.New(FlightId.New(), "EF-789", LongDestination, DateTime.UtcNow.AddDays(3), 200, FlightStatus.Boarding);
}