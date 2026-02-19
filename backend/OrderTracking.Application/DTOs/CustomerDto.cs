namespace OrderTracking.Application.Customers.DTOs;

public record CustomerDto(
    int Id,
    string Name,
    string Email,
    bool IsActive,
    DateTime CreatedAt
);