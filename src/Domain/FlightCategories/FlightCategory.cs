namespace Domain.FlightCategories;

public class FlightCategory
{
    public FlightCategoryId Id { get; private set; }
    public string Name { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private FlightCategory(
        FlightCategoryId id,
        string name,
        DateTime createdAt)
    {
        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }

    public static FlightCategory New(
        FlightCategoryId id,
        string name)
        => new(id, name, DateTime.UtcNow);
}