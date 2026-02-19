namespace OrderTracking.Application.Customers.DTOs;

public record CustomerCreateRequest(
    string Name,
    string Email,
    bool IsActive
);