using Microsoft.EntityFrameworkCore;
using FactoryMinApi.Data;
using FactoryMinApi.DTOs;
using FactoryMinApi.Models;
using FactoryMinApi.Interfaces;

namespace FactoryMinApi.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/products").WithTags("Products");
        
        group.MapGet("/", GetAllProducts);
        group.MapGet("/{id:int}", GetProductById);
        group.MapPost("/", CreateProduct);
        group.MapPut("/{id:int}", UpdateProduct);
        group.MapDelete("/{id:int}", DeleteProduct);
        group.MapGet("/category/{categoryId:int}", GetProductsByCategory);
    }
    
    private static async Task<IResult> GetAllProducts(ApplicationDbContext context)
    {
        var products = await context.Products
            .Include(p => p.Category)
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.CategoryId, p.Category.Name))
            .ToListAsync();
        return Results.Ok(products);
    }
    
    private static async Task<IResult> GetProductById(int id, ApplicationDbContext context)
    {
        var product = await context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (product == null)
            return Results.NotFound();
        
        return Results.Ok(new ProductDto(product.Id, product.Name, product.Description, 
            product.Price, product.CategoryId, product.Category.Name));
    }
    
    private static async Task<IResult> CreateProduct(
        CreateProductDto dto, 
        ApplicationDbContext context,
        IEntityFactoryProvider factoryProvider)
    {
        try
        {
            var factory = factoryProvider.GetFactory<Product>();
            var product = await factory.CreateEntityAsync(dto);
            
            if (!factory.ValidateEntity(product))
            {
                return Results.BadRequest("Invalid product data");
            }
            
            context.Products.Add(product);
            await context.SaveChangesAsync();
            
            var category = await context.Categories.FindAsync(product.CategoryId);
            return Results.Created($"/api/products/{product.Id}", 
                new ProductDto(product.Id, product.Name, product.Description, product.Price, 
                    product.CategoryId, category!.Name));
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }
    
    private static async Task<IResult> UpdateProduct(
        int id, 
        UpdateProductDto dto, 
        ApplicationDbContext context,
        IEntityFactoryProvider factoryProvider)
    {
        var existingProduct = await context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        if (existingProduct == null)
            return Results.NotFound();
        
        try
        {
            var factory = factoryProvider.GetFactory<Product>();
            var updatedProduct = await factory.CreateEntityAsync(dto);
            
            if (!factory.ValidateEntity(updatedProduct))
            {
                return Results.BadRequest("Invalid product data");
            }
            
            existingProduct.Name = updatedProduct.Name;
            existingProduct.Description = updatedProduct.Description;
            existingProduct.Price = updatedProduct.Price;
            existingProduct.CategoryId = updatedProduct.CategoryId;
            
            await context.SaveChangesAsync();
            
            if (existingProduct.CategoryId != dto.CategoryId)
            {
                await context.Entry(existingProduct).Reference(p => p.Category).LoadAsync();
            }
            
            return Results.Ok(new ProductDto(existingProduct.Id, existingProduct.Name, existingProduct.Description, 
                existingProduct.Price, existingProduct.CategoryId, existingProduct.Category.Name));
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }
    
    private static async Task<IResult> DeleteProduct(int id, ApplicationDbContext context)
    {
        var product = await context.Products.FindAsync(id);
        if (product == null)
            return Results.NotFound();
        
        context.Products.Remove(product);
        await context.SaveChangesAsync();
        
        return Results.NoContent();
    }
    
    private static async Task<IResult> GetProductsByCategory(int categoryId, ApplicationDbContext context)
    {
        var products = await context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId)
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.CategoryId, p.Category.Name))
            .ToListAsync();
        return Results.Ok(products);
    }
}