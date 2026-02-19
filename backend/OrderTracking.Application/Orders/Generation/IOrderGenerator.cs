namespace OrderTracking.Application.Orders.Generation;

public interface IOrderGenerator
{
    Task GenerateForActiveCustomersAsync(CancellationToken ct);
}