using OrderTracking.Application.Common.Models;
using OrderTracking.Application.Orders.DTOs;

namespace OrderTracking.Application.Abstractions;

public interface IOrderRepository
{
    Task AddAsync(Domain.Entities.Order order, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);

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