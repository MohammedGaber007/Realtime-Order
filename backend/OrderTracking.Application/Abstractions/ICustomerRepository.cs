using OrderTracking.Application.DTOs;
using OrderTracking.Domain.Entities;

namespace OrderTracking.Application.Abstractions;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Customer>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Customer customer, CancellationToken ct = default);
    void Update(Customer customer);
    void Remove(Customer customer);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<List<CustomerCardDto>> GetDashboardAsync(CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}