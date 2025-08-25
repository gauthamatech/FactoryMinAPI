using Microsoft.EntityFrameworkCore;
using FactoryMinApi.Data;
using FactoryMinApi.DTOs;
using FactoryMinApi.Models;
using FactoryMinApi.Interfaces;

namespace FactoryMinApi.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/categories").WithTags("Categories");
        
        group.MapGet("/", GetAllCategories);
        group.MapGet("/{id:int}", GetCategoryById);
        group.MapPost("/", CreateCategory);
        group.MapPut("/{id:int}", UpdateCategory);
        group.MapDelete("/{id:int}", DeleteCategory);
    }
    
    private static async Task<IResult> GetAllCategories(ApplicationDbContext context)
    {
        var categories = await context.Categories
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToListAsync();
        return Results.Ok(categories);
    }
    
    private static async Task<IResult> GetCategoryById(int id, ApplicationDbContext context)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return Results.NotFound();
        
        return Results.Ok(new CategoryDto(category.Id, category.Name, category.Description));
    }
    
    private static async Task<IResult> CreateCategory(
        CreateCategoryDto dto, 
        ApplicationDbContext context,
        IEntityFactoryProvider factoryProvider)
    {
        try
        {
            var factory = factoryProvider.GetFactory<Category>();
            var category = await factory.CreateEntityAsync(dto);
            
            if (!factory.ValidateEntity(category))
            {
                return Results.BadRequest("Invalid category data");
            }
            
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            
            return Results.Created($"/api/categories/{category.Id}", 
                new CategoryDto(category.Id, category.Name, category.Description));
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }
    
    private static async Task<IResult> UpdateCategory(
        int id, 
        UpdateCategoryDto dto, 
        ApplicationDbContext context,
        IEntityFactoryProvider factoryProvider)
    {
        var existingCategory = await context.Categories.FindAsync(id);
        if (existingCategory == null)
            return Results.NotFound();
        
        try
        {
            var factory = factoryProvider.GetFactory<Category>();
            var updatedCategory = await factory.CreateEntityAsync(dto);
            
            if (!factory.ValidateEntity(updatedCategory))
            {
                return Results.BadRequest("Invalid category data");
            }
            
            existingCategory.Name = updatedCategory.Name;
            existingCategory.Description = updatedCategory.Description;
            
            await context.SaveChangesAsync();
            
            return Results.Ok(new CategoryDto(existingCategory.Id, existingCategory.Name, existingCategory.Description));
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }
    
    private static async Task<IResult> DeleteCategory(int id, ApplicationDbContext context)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return Results.NotFound();
        
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
        
        return Results.NoContent();
    }
}