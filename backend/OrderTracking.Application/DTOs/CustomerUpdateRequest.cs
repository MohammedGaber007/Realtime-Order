namespace OrderTracking.Application.Customers.DTOs;

public record CustomerUpdateRequest(
    string Name,
    string Email,
    bool IsActive
);