using FactoryMinApi.Interfaces;
using FactoryMinApi.Models;
using FactoryMinApi.DTOs;
using FactoryMinApi.Data;
using Microsoft.EntityFrameworkCore;

namespace FactoryMinApi.Factories;

public class ProductFactory : IEntityFactory<Product>
{
    private readonly ApplicationDbContext _context;

    public ProductFactory(ApplicationDbContext context)
    {
        _context = context;
    }

    public Product CreateEntity()
    {
        return new Product();
    }

    public Product CreateEntity(object parameters)
    {
        return parameters switch
        {
            CreateProductDto dto => new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            },
            UpdateProductDto dto => new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId
            },
            (string name, string description, decimal price, int categoryId) => new Product
            {
                Name = name,
                Description = description,
                Price = price,
                CategoryId = categoryId
            },
            _ => throw new ArgumentException("Invalid parameters for Product creation", nameof(parameters))
        };
    }

    public async Task<Product> CreateEntityAsync(object parameters)
    {
        var product = CreateEntity(parameters);
        
        // Validate that category exists
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
        if (!categoryExists)
        {
            throw new InvalidOperationException($"Category with ID {product.CategoryId} does not exist");
        }

        return product;
    }

    public bool ValidateEntity(Product entity)
    {
        if (entity == null) return false;
        if (string.IsNullOrWhiteSpace(entity.Name)) return false;
        if (entity.Name.Length > 200) return false;
        if (entity.Description?.Length > 1000) return false;
        if (entity.Price <= 0) return false;
        if (entity.CategoryId <= 0) return false;

        return true;
    }
}