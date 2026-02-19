using Microsoft.Extensions.DependencyInjection;
using OrderTracking.Application.Customers;
using OrderTracking.Application.Orders;

namespace OrderTracking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IOrdersService, OrdersService>();
        return services;
    }
}