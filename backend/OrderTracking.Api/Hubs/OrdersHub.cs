using Microsoft.AspNetCore.SignalR;

namespace OrderTracking.Api.Hubs;

public class OrdersHub : Hub
{
    public Task JoinCustomer(int customerId)
        => Groups.AddToGroupAsync(Context.ConnectionId, GroupName(customerId));

    public Task LeaveCustomer(int customerId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(customerId));

    public static string GroupName(int customerId) => $"customer-{customerId}";
}