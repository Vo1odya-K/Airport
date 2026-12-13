using Domain.Flights;

namespace Application.Common.Interfaces;

public interface INotificationService
{
    Task NotifyFlightCreated(
        Flight flight,
        CancellationToken cancellationToken);
}