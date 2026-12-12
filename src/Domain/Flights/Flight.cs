using Domain.FlightCategories;
using Domain.FlightCategoryLinks;
using Domain.FlightImages;

namespace Domain.Flights;

public class Flight
{
    public FlightId Id { get; private set; }

    public string FlightNumber { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }

    public string Destination { get; private set; }
    public DateTime DepartureTime { get; private set; }
    public int SeatsCount { get; private set; }
    public FlightStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public FlightAttributes Attributes { get; private set; }

    private readonly List<FlightCategoryLink> _categoryLinks = new();
    private readonly List<FlightImage> _images = new();

    public IReadOnlyCollection<FlightCategoryLink> CategoryLinks
        => _categoryLinks.AsReadOnly();

    public IReadOnlyCollection<FlightImage> Images
        => _images.AsReadOnly();

    private Flight(
        FlightId id,
        string flightNumber,
        string destination,
        DateTime departureTime,
        int seatsCount,
        FlightStatus status,
        DateTime createdAt)
    {
        Id = id;
        FlightNumber = flightNumber;
        Destination = destination;
        DepartureTime = departureTime;
        SeatsCount = seatsCount;
        Status = status;
        CreatedAt = createdAt;

        Title = flightNumber;
        Description = $"Flight to {destination}";
        Attributes = FlightAttributes.Empty();
    }

    public static Flight New(
        FlightId id,
        string flightNumber,
        string destination,
        DateTime departureTime,
        int seatsCount,
        FlightStatus status)
        => new(
            id,
            flightNumber,
            destination,
            departureTime,
            seatsCount,
            status,
            DateTime.UtcNow);

    public static Flight New(
        FlightId id,
        string flightNumber,
        string title,
        string description,
        string destination,
        DateTime departureTime,
        int seatsCount,
        FlightStatus status,
        FlightAttributes attributes,
        IEnumerable<FlightCategoryId> categoryIds)
    {
        var flight = New(
            id,
            flightNumber,
            destination,
            departureTime,
            seatsCount,
            status);

        flight.Title = title;
        flight.Description = description;
        flight.Attributes = attributes;

        flight.SyncCategories(categoryIds);
        flight.UpdatedAt = null;

        return flight;
    }

    public void UpdateDetails(
        string flightNumber,
        string destination,
        DateTime departureTime,
        int seatsCount,
        FlightStatus status)
    {
        FlightNumber = flightNumber;
        Destination = destination;
        DepartureTime = departureTime;
        SeatsCount = seatsCount;
        Status = status;

        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string flightNumber,
        string title,
        string description,
        string destination,
        DateTime departureTime,
        int seatsCount,
        FlightStatus status,
        FlightAttributes attributes)
    {
        UpdateDetails(
            flightNumber,
            destination,
            departureTime,
            seatsCount,
            status);

        Title = title;
        Description = description;
        Attributes = attributes;
    }

    public void SyncCategories(
        IEnumerable<FlightCategoryId> categoryIds)
    {
        var ids = categoryIds.ToHashSet();

        _categoryLinks.RemoveAll(
            link => !ids.Contains(link.CategoryId));

        var existingIds = _categoryLinks
            .Select(link => link.CategoryId)
            .ToHashSet();

        foreach (var categoryId in ids)
        {
            if (!existingIds.Contains(categoryId))
            {
                _categoryLinks.Add(
                    FlightCategoryLink.New(Id, categoryId));
            }
        }

        UpdatedAt = DateTime.UtcNow;
    }

    public FlightImage AddImage(string originalName)
    {
        var image = FlightImage.New(
            FlightImageId.New(),
            originalName,
            Id);

        _images.Add(image);

        UpdatedAt = DateTime.UtcNow;

        return image;
    }
}