using Microsoft.AspNetCore.SignalR;
using OrderTracking.Api.Hubs;
using OrderTracking.Application.Orders.Generation;

namespace OrderTracking.Api.Realtime;

public class SignalROrderNotifier : IOrderNotifier
{
    private readonly IHubContext<OrdersHub> _hub;

    public SignalROrderNotifier(IHubContext<OrdersHub> hub) => _hub = hub;

    public Task NotifyOrderCreatedAsync(OrderCreatedEvent evt, CancellationToken ct)
        => _hub.Clients
            .Group(OrdersHub.GroupName(evt.CustomerId))
            .SendAsync("OrderCreated", evt, cancellationToken: ct);
}