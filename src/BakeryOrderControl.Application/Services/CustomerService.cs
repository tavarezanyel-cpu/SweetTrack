using BakeryOrderControl.Application.Exceptions;
using BakeryOrderControl.Application.Interfaces;
using BakeryOrderControl.Application.Mapping;
using BakeryOrderControl.Contracts;
using BakeryOrderControl.Domain.Entities;
using BakeryOrderControl.Domain.Exceptions;

namespace BakeryOrderControl.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IRepository<Customer> _customers;
    private readonly IOrderRepository _orders;

    public CustomerService(IRepository<Customer> customers, IOrderRepository orders)
    {
        _customers = customers;
        _orders = orders;
    }

    public async Task<List<CustomerDto>> GetAllAsync(string? search = null)
    {
        // The filter runs in the database, not in memory. A number also searches by ID.
        List<Customer> list;
        if (string.IsNullOrWhiteSpace(search))
        {
            list = await _customers.GetAllAsync();
        }
        else if (int.TryParse(search.Trim().TrimStart('#'), out var id))
        {
            list = await _customers.FindAsync(c => c.Id == id || c.Phone.Contains(search));
        }
        else
        {
            list = await _customers.FindAsync(c => c.Name.Contains(search) || c.Phone.Contains(search) || c.Email.Contains(search));
        }

        return list.OrderBy(c => c.Name).Select(Mapper.ToDto).ToList();
    }

    public async Task<CustomerDto> GetByIdAsync(int id) => Mapper.ToDto(await GetEntityAsync(id));

    public async Task<CustomerDto> CreateAsync(CustomerDto dto)
    {
        Validate(dto);
        await EnsureUniqueEmailAsync(dto, 0);
        var entity = new Customer(dto.Name.Trim(), dto.Phone.Trim(), dto.Email.Trim(), dto.Address.Trim());
        await _customers.AddAsync(entity);
        await _customers.SaveChangesAsync();
        return Mapper.ToDto(entity);
    }

    public async Task<CustomerDto> UpdateAsync(int id, CustomerDto dto)
    {
        Validate(dto);
        await EnsureUniqueEmailAsync(dto, id);
        var entity = await GetEntityAsync(id);
        entity.Name = dto.Name.Trim();
        entity.Phone = dto.Phone.Trim();
        entity.Email = dto.Email.Trim();
        entity.Address = dto.Address.Trim();
        _customers.Update(entity);
        await _customers.SaveChangesAsync();
        return Mapper.ToDto(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetEntityAsync(id);
        if (await _orders.AnyForCustomerAsync(id))
            throw new DomainException("This customer has orders and cannot be deleted.");
        _customers.Remove(entity);
        await _customers.SaveChangesAsync();
    }

    private async Task EnsureUniqueEmailAsync(CustomerDto dto, int currentId)
    {
        var email = dto.Email.Trim();
        if (email.Length == 0) return;
        var same = await _customers.FindAsync(c => c.Email == email && c.Id != currentId);
        if (same.Count > 0) throw new DomainException("Another customer already uses this e-mail.");
    }

    private async Task<Customer> GetEntityAsync(int id) =>
        await _customers.GetByIdAsync(id) ?? throw new NotFoundException($"Customer {id} was not found.");

    private static void Validate(CustomerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) throw new DomainException("The customer name is required.");
        if (string.IsNullOrWhiteSpace(dto.Phone)) throw new DomainException("The customer phone is required.");
        dto.Email ??= string.Empty;
        dto.Address ??= string.Empty;
    }
}
