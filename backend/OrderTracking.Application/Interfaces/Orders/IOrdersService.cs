using OrderTracking.Application.Common.Models;
using OrderTracking.Application.Orders.DTOs;

namespace OrderTracking.Application.Orders;

public interface IOrdersService
{
    Task<PagedResult<OrderDto>> GetCustomerOrdersAsync(
        int customerId,
        int page,
        int pageSize,
        DateTime? from,
        DateTime? to,
        decimal? minAmount,
        decimal? maxAmount,
        CancellationToken ct = default);
}