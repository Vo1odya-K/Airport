namespace Domain.Flights;

public record FlightId(Guid Value)
{
    public static FlightId Empty() => new(Guid.Empty);
    public static FlightId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}