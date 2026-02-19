namespace OrderTracking.Application.DTOs;

public record CustomerCardDto(
    int Id,
    string Name,
    string Email,
    bool IsActive,
    DateTime CreatedAt,
    int TotalOrdersCount,
    DateTime? LatestOrderTime
);