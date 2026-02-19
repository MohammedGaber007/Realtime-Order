using Microsoft.EntityFrameworkCore;
using OrderTracking.Application.Abstractions;
using OrderTracking.Application.DTOs;
using OrderTracking.Domain.Entities;
using OrderTracking.Infrastructure.Persistence;

namespace OrderTracking.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _db;
    public CustomerRepository(AppDbContext db) => _db = db;

    public Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default)
        => _db.Customers.Include(c => c.Orders).FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<List<Customer>> GetAllAsync(CancellationToken ct = default)
        => _db.Customers.AsNoTracking().ToListAsync(ct);

    public Task AddAsync(Customer customer, CancellationToken ct = default)
        => _db.Customers.AddAsync(customer, ct).AsTask();

    public void Update(Customer customer) => _db.Customers.Update(customer);

    public void Remove(Customer customer) => _db.Customers.Remove(customer);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => _db.Customers.AnyAsync(c => c.Email == email, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
    public Task<List<CustomerCardDto>> GetDashboardAsync(CancellationToken ct = default)
    {
        return _db.Customers
            .AsNoTracking()
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CustomerCardDto(
                c.Id,
                c.Name,
                c.Email,
                c.IsActive,
                c.CreatedAt,
                c.Orders.Count(),
                c.Orders
                    .OrderByDescending(o => o.CreatedAt)
                    .Select(o => (DateTime?)o.CreatedAt)
                    .FirstOrDefault()
            ))
            .ToListAsync(ct);
    }
}