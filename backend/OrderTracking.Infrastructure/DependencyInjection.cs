using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderTracking.Application.Abstractions;
using OrderTracking.Application.Orders.Generation;
using OrderTracking.Infrastructure.Orders;
using OrderTracking.Infrastructure.Persistence;
using OrderTracking.Infrastructure.Repositories;

namespace OrderTracking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<IOrderGenerator, OrderGenerator>();
        services.AddHostedService<OrderGenerationWorker>();

        return services;
    }
}