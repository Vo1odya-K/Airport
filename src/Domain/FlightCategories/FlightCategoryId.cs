namespace Domain.FlightCategories;

public record FlightCategoryId(Guid Value)
{
    public static FlightCategoryId Empty() => new(Guid.Empty);

    public static FlightCategoryId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}