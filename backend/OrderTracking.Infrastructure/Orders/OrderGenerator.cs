using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderTracking.Application.Orders.Generation;
using OrderTracking.Domain.Entities;
using OrderTracking.Infrastructure.Persistence;

namespace OrderTracking.Infrastructure.Orders;

public class OrderGenerator : IOrderGenerator
{
    private readonly AppDbContext _db;
    private readonly IOrderNotifier _notifier;
    private readonly ILogger<OrderGenerator> _logger;
    private readonly Random _rng = new();

    public OrderGenerator(AppDbContext db, IOrderNotifier notifier, ILogger<OrderGenerator> logger)
    {
        _db = db;
        _notifier = notifier;
        _logger = logger;
    }

    public async Task GenerateForActiveCustomersAsync(CancellationToken ct)
    {
        var customers = await _db.Customers
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Select(c => new { c.Id, c.Name })
            .ToListAsync(ct);

        foreach (var c in customers)
        {
            ct.ThrowIfCancellationRequested();

            var order = new Order
            {
                CustomerId = c.Id,
                Description = $"Random order for {c.Name} - #{_rng.Next(1000, 9999)}",
                Amount = Math.Round((decimal)(_rng.NextDouble() * 490 + 10), 2),
                CreatedAt = DateTime.UtcNow
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("Generated order {OrderId} for customer {CustomerId}", order.Id, c.Id);

            await _notifier.NotifyOrderCreatedAsync(
                new OrderCreatedEvent(order.CustomerId, order.Id, order.Description, order.Amount, order.CreatedAt),
                ct);
        }
    }
}