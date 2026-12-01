namespace Domain.Flights;

public class Flight
{
    public FlightId Id { get; }
    public string FlightNumber { get; private set; }
    public string Destination { get; private set; }
    public DateTime DepartureTime { get; private set; }
    public int SeatsCount { get; private set; }
    public FlightStatus Status { get; private set; }
    public DateTime CreatedAt { get; }

    private Flight(FlightId id, string flightNumber, string destination, DateTime departureTime, int seatsCount, FlightStatus status, DateTime createdAt)
    {
        Id = id;
        FlightNumber = flightNumber;
        Destination = destination;
        DepartureTime = departureTime;
        SeatsCount = seatsCount;
        Status = status;
        CreatedAt = createdAt;
    }

    public static Flight New(FlightId id, string flightNumber, string destination, DateTime departureTime, int seatsCount, FlightStatus status)
        => new(id, flightNumber, destination, departureTime, seatsCount, status, DateTime.UtcNow);

    public void UpdateDetails(string flightNumber, string destination, DateTime departureTime, int seatsCount, FlightStatus status)
    {
        FlightNumber = flightNumber;
        Destination = destination;
        DepartureTime = departureTime;
        SeatsCount = seatsCount;
        Status = status;
    }
}