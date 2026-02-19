namespace OrderTracking.Domain.Entities;

public class Order
{
    public int Id { get; set; }           // OrderId
    public int CustomerId { get; set; }   // FK
    public string Description { get; set; } = default!;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Customer Customer { get; set; } = default!;
}