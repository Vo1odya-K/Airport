using Domain.Flights;

namespace Application.Flights.Exceptions;

public abstract class FlightException(FlightId flightId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public FlightId FlightId { get; } = flightId;
}

public class FlightAlreadyExistsException(FlightId flightId, string flightNumber)
    : FlightException(flightId, $"Flight with number '{flightNumber}' already exists.");

public class FlightNotFoundException(FlightId flightId)
    : FlightException(flightId, $"Flight not found under id '{flightId}'.");

public class FlightUnhandledException(FlightId flightId, Exception? innerException = null)
    : FlightException(flightId, $"Unhandled exception under id '{flightId}'.", innerException);