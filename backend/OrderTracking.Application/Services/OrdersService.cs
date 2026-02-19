using OrderTracking.Application.Abstractions;
using OrderTracking.Application.Common.Models;
using OrderTracking.Application.Orders.DTOs;

namespace OrderTracking.Application.Orders;

public class OrdersService : IOrdersService
{
    private readonly IOrderRepository _orders;

    public OrdersService(IOrderRepository orders) => _orders = orders;

    public Task<PagedResult<OrderDto>> GetCustomerOrdersAsync(
        int customerId,
        int page,
        int pageSize,
        DateTime? from,
        DateTime? to,
        decimal? minAmount,
        decimal? maxAmount,
        CancellationToken ct = default)
        => _orders.GetCustomerOrdersAsync(customerId, page, pageSize, from, to, minAmount, maxAmount, ct);
}