using BakeryOrderControl.Application.Exceptions;
using BakeryOrderControl.Application.Interfaces;
using BakeryOrderControl.Application.Mapping;
using BakeryOrderControl.Contracts;
using BakeryOrderControl.Domain.Entities;
using BakeryOrderControl.Domain.Exceptions;

namespace BakeryOrderControl.Application.Services;

public class ProductService : IProductService
{
    private readonly IRepository<Product> _products;
    private readonly IOrderRepository _orders;

    public ProductService(IRepository<Product> products, IOrderRepository orders)
    {
        _products = products;
        _orders = orders;
    }

    public async Task<List<ProductDto>> GetAllAsync() =>
        (await _products.GetAllAsync()).OrderBy(p => p.Name).Select(Mapper.ToDto).ToList();

    public async Task<ProductDto> GetByIdAsync(int id) => Mapper.ToDto(await GetEntityAsync(id));

    public async Task<ProductDto> CreateAsync(ProductDto dto)
    {
        Validate(dto);
        var name = dto.Name.Trim();
        var flavor = dto.Flavor?.Trim() ?? string.Empty;
        Product entity = dto.Category switch
        {
            "Cake" => new Cake(name, dto.BasePrice, dto.Servings ?? 8, flavor),
            "Cupcake" => new Cupcake(name, dto.BasePrice, dto.Units ?? 6, flavor),
            "Cookie" => new Cookie(name, dto.BasePrice, dto.Units ?? 12),
            "Bread" => new Bread(name, dto.BasePrice, dto.Grams ?? 500),
            "Pastry" => new Pastry(name, dto.BasePrice, flavor),
            "Drink" => new Drink(name, dto.BasePrice, dto.Milliliters ?? 250),
            _ => throw new DomainException("Unknown product category.")
        };
        await _products.AddAsync(entity);
        await _products.SaveChangesAsync();
        return Mapper.ToDto(entity);
    }

    public async Task<ProductDto> UpdateAsync(int id, ProductDto dto)
    {
        Validate(dto);
        var entity = await GetEntityAsync(id);
        if (entity.Category != dto.Category)
            throw new DomainException("The category of an existing product cannot be changed.");

        entity.Name = dto.Name.Trim();
        entity.BasePrice = dto.BasePrice;
        switch (entity)
        {
            case Cake cake:
                cake.Servings = dto.Servings ?? cake.Servings;
                cake.Flavor = dto.Flavor?.Trim() ?? cake.Flavor;
                break;
            case Cupcake cupcake:
                cupcake.Pieces = dto.Units ?? cupcake.Pieces;
                cupcake.Flavor = dto.Flavor?.Trim() ?? cupcake.Flavor;
                break;
            case Cookie cookie:
                cookie.Units = dto.Units ?? cookie.Units;
                break;
            case Bread bread:
                bread.Grams = dto.Grams ?? bread.Grams;
                break;
            case Pastry pastry:
                pastry.Flavor = dto.Flavor?.Trim() ?? pastry.Flavor;
                break;
            case Drink drink:
                drink.Milliliters = dto.Milliliters ?? drink.Milliliters;
                break;
        }

        _products.Update(entity);
        await _products.SaveChangesAsync();
        return Mapper.ToDto(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetEntityAsync(id);
        if (await _orders.AnyForProductAsync(id))
            throw new DomainException("This product is part of existing orders and cannot be deleted.");
        _products.Remove(entity);
        await _products.SaveChangesAsync();
    }

    private async Task<Product> GetEntityAsync(int id) =>
        await _products.GetByIdAsync(id) ?? throw new NotFoundException($"Product {id} was not found.");

    private static void Validate(ProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) throw new DomainException("The product name is required.");
        if (dto.BasePrice <= 0) throw new DomainException("The price must be greater than zero.");
        if (dto.Category == "Cake" && dto.Servings is <= 0) throw new DomainException("Servings must be greater than zero.");
        if (dto.Category is "Cookie" or "Cupcake" && dto.Units is <= 0) throw new DomainException("Units must be greater than zero.");
        if (dto.Category == "Bread" && dto.Grams is <= 0) throw new DomainException("Grams must be greater than zero.");
        if (dto.Category == "Drink" && dto.Milliliters is <= 0) throw new DomainException("Milliliters must be greater than zero.");
    }
}
