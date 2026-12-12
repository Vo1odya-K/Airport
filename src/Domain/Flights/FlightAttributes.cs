namespace Domain.Flights;

public class FlightAttributes
{
    public string? Terminal { get; private set; }
    public string? Gate { get; private set; }
    public string? AircraftModel { get; private set; }

    private FlightAttributes()
    {
    }

    private FlightAttributes(
        string? terminal,
        string? gate,
        string? aircraftModel)
    {
        Terminal = terminal;
        Gate = gate;
        AircraftModel = aircraftModel;
    }

    public static FlightAttributes New(
        string? terminal,
        string? gate,
        string? aircraftModel)
        => new(terminal, gate, aircraftModel);

    public static FlightAttributes Empty()
        => new(null, null, null);
}