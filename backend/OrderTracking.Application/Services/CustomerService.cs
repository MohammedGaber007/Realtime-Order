using OrderTracking.Application.Abstractions;
using OrderTracking.Application.Common.Exceptions;
using OrderTracking.Application.Customers.DTOs;
using OrderTracking.Application.DTOs;
using OrderTracking.Domain.Entities;

namespace OrderTracking.Application.Customers;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;

    public CustomerService(ICustomerRepository repo) => _repo = repo;

    public async Task<List<CustomerDto>> GetAllAsync(CancellationToken ct = default)
    {
        var customers = await _repo.GetAllAsync(ct);
        return customers
            .OrderByDescending(c => c.CreatedAt)
            .Select(ToDto)
            .ToList();
    }

    public async Task<CustomerDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var customer = await _repo.GetByIdAsync(id, ct);
        return customer is null ? null : ToDto(customer);
    }

    public async Task<CustomerDto> CreateAsync(CustomerCreateRequest request, CancellationToken ct = default)
    {
        request = Normalize(request);

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new AppException("Name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new AppException("Email is required.");

        var emailExists = await _repo.EmailExistsAsync(request.Email, ct);
        if (emailExists)
            throw new AppException("Email already exists.", 409);

        var customer = new Customer
        {
            Name = request.Name,
            Email = request.Email,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(customer, ct);
        await _repo.SaveChangesAsync(ct);

        return ToDto(customer);
    }
    public Task<List<CustomerCardDto>> GetDashboardAsync(CancellationToken ct = default)
            => _repo.GetDashboardAsync(ct);
    public async Task<bool> UpdateAsync(int id, CustomerUpdateRequest request, CancellationToken ct = default)
    {
        request = Normalize(request);

        var customer = await _repo.GetByIdAsync(id, ct);
        if (customer is null)
            return false;

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new AppException("Name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new AppException("Email is required.");

       
        if (!string.Equals(customer.Email, request.Email, StringComparison.OrdinalIgnoreCase))
        {
            var exists = await _repo.EmailExistsAsync(request.Email, ct);
            if (exists)
                throw new AppException("Email already exists.", 409);
        }

        customer.Name = request.Name;
        customer.Email = request.Email;
        customer.IsActive = request.IsActive;

        _repo.Update(customer);
        await _repo.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var customer = await _repo.GetByIdAsync(id, ct);
        if (customer is null)
            return false;

        _repo.Remove(customer);
        await _repo.SaveChangesAsync(ct); // cascade deletes orders

        return true;
    }

    private static CustomerDto ToDto(Customer c)
        => new(c.Id, c.Name, c.Email, c.IsActive, c.CreatedAt);

    private static CustomerCreateRequest Normalize(CustomerCreateRequest r)
        => r with { Name = r.Name?.Trim() ?? "", Email = r.Email?.Trim().ToLowerInvariant() ?? "" };

    private static CustomerUpdateRequest Normalize(CustomerUpdateRequest r)
        => r with { Name = r.Name?.Trim() ?? "", Email = r.Email?.Trim().ToLowerInvariant() ?? "" };


}