namespace OrderTracking.Application.Orders.Generation;

public record OrderCreatedEvent(
    int CustomerId,
    int OrderId,
    string Description,
    decimal Amount,
    DateTime CreatedAt
);