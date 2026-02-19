namespace OrderTracking.Application.Orders.Generation;

public interface IOrderNotifier
{
    Task NotifyOrderCreatedAsync(OrderCreatedEvent evt, CancellationToken ct);
}