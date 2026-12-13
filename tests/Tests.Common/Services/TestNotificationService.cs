using System.Collections.Concurrent;
using Application.Common.Interfaces;
using Domain.Flights;

namespace Tests.Common.Services;

public class TestNotificationService : INotificationService
{
    private readonly ConcurrentQueue<FlightId> _notifications = new();

    public IReadOnlyCollection<FlightId> Notifications
        => _notifications.ToArray();

    public Task NotifyFlightCreated(
        Flight flight,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _notifications.Enqueue(flight.Id);

        return Task.CompletedTask;
    }

    public void Clear()
    {
        _notifications.Clear();
    }
}