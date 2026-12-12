using BakeryOrderControl.Contracts;

namespace BakeryOrderControl.Application.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync(string? search = null);
    Task<CustomerDto> GetByIdAsync(int id);
    Task<CustomerDto> CreateAsync(CustomerDto dto);
    Task<CustomerDto> UpdateAsync(int id, CustomerDto dto);
    Task DeleteAsync(int id);
}

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(ProductDto dto);
    Task<ProductDto> UpdateAsync(int id, ProductDto dto);
    Task DeleteAsync(int id);
}

public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync();
    Task<OrderDto> CreateAsync(CreateOrderRequest request);
    Task<OrderDto> MarkAsDeliveredAsync(int id);
    Task<OrderDto> CancelAsync(int id);

    // Method overloading: the same search, three different criteria.
    Task<OrderDto> FindAsync(int id);
    Task<List<OrderDto>> FindAsync(string customer);
    Task<List<OrderDto>> FindAsync(DateTime date);
}
