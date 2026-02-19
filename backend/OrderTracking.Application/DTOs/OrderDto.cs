namespace OrderTracking.Application.Orders.DTOs;

public record OrderDto(
    int Id,
    string Description,
    decimal Amount,
    DateTime CreatedAt
);