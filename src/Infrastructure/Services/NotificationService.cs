using Application.Common.Interfaces;
using Domain.Flights;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class NotificationService(
    ILogger<NotificationService> logger) : INotificationService
{
    public Task NotifyFlightCreated(
        Flight flight,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Flight created: {FlightId}, {FlightNumber}, {Title}, {Destination}",
            flight.Id.Value,
            flight.FlightNumber,
            flight.Title,
            flight.Destination);

        return Task.CompletedTask;
    }
}