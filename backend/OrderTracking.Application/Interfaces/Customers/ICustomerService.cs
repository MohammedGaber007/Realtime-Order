using OrderTracking.Application.Customers.DTOs;
using OrderTracking.Application.DTOs;

namespace OrderTracking.Application.Customers;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync(CancellationToken ct = default);
    Task<CustomerDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CustomerDto> CreateAsync(CustomerCreateRequest request, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, CustomerUpdateRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<List<CustomerCardDto>> GetDashboardAsync(CancellationToken ct = default);
}