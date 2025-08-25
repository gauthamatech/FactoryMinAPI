using FactoryMinApi.Interfaces;
using FactoryMinApi.Models;
using FactoryMinApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace FactoryMinApi.Factories;

public class CategoryFactory : IEntityFactory<Category>
{
    public Category CreateEntity()
    {
        return new Category();
    }

    public Category CreateEntity(object parameters)
    {
        return parameters switch
        {
            CreateCategoryDto dto => new Category
            {
                Name = dto.Name,
                Description = dto.Description
            },
            UpdateCategoryDto dto => new Category
            {
                Name = dto.Name,
                Description = dto.Description
            },
            (string name, string description) => new Category
            {
                Name = name,
                Description = description
            },
            _ => throw new ArgumentException("Invalid parameters for Category creation", nameof(parameters))
        };
    }

    public async Task<Category> CreateEntityAsync(object parameters)
    {
        // For Category, we don't need async operations for basic creation
        // But this could be extended for complex validation scenarios
        await Task.CompletedTask;
        return CreateEntity(parameters);
    }

    public bool ValidateEntity(Category entity)
    {
        if (entity == null) return false;
        if (string.IsNullOrWhiteSpace(entity.Name)) return false;
        if (entity.Name.Length > 100) return false;
        if (entity.Description?.Length > 500) return false;

        return true;
    }
}