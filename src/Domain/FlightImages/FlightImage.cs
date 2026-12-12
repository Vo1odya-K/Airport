using Domain.Flights;

namespace Domain.FlightImages;

public class FlightImage
{
    public FlightImageId Id { get; private set; }
    public string OriginalName { get; private set; }
    public FlightId FlightId { get; private set; }

    private FlightImage(
        FlightImageId id,
        string originalName,
        FlightId flightId)
    {
        Id = id;
        OriginalName = originalName;
        FlightId = flightId;
    }

    public static FlightImage New(
        FlightImageId id,
        string originalName,
        FlightId flightId)
        => new(id, originalName, flightId);
}