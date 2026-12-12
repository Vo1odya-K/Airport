namespace Domain.FlightImages;

public record FlightImageId(Guid Value)
{
    public static FlightImageId Empty() => new(Guid.Empty);

    public static FlightImageId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}