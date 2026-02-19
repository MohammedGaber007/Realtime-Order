using Microsoft.EntityFrameworkCore;
using OrderTracking.Application.Abstractions;
using OrderTracking.Application.Common.Models;
using OrderTracking.Application.Orders.DTOs;
using OrderTracking.Domain.Entities;
using OrderTracking.Infrastructure.Persistence;

namespace OrderTracking.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;

    public Task AddAsync(Order order, CancellationToken ct = default)
        => _db.Orders.AddAsync(order, ct).AsTask();

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);

    public async Task<PagedResult<OrderDto>> GetCustomerOrdersAsync(
        int customerId,
        int page,
        int pageSize,
        DateTime? from,
        DateTime? to,
        decimal? minAmount,
        decimal? maxAmount,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 200) pageSize = 200;

        var q = _db.Orders.AsNoTracking().Where(o => o.CustomerId == customerId);

        if (from.HasValue) q = q.Where(o => o.CreatedAt >= from.Value);
        if (to.HasValue) q = q.Where(o => o.CreatedAt <= to.Value);
        if (minAmount.HasValue) q = q.Where(o => o.Amount >= minAmount.Value);
        if (maxAmount.HasValue) q = q.Where(o => o.Amount <= maxAmount.Value);

        var total = await q.CountAsync(ct);

        var items = await q
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderDto(o.Id, o.Description, o.Amount, o.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<OrderDto>(items, page, pageSize, total);
    }
}