using FactoryMinApi.Interfaces;
using FactoryMinApi.Models;

namespace FactoryMinApi.Factories;

public class EntityFactoryProvider : IEntityFactoryProvider
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<Type, Type> _factoryMappings;

    public EntityFactoryProvider(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _factoryMappings = new Dictionary<Type, Type>
        {
            { typeof(Category), typeof(CategoryFactory) },
            { typeof(Product), typeof(ProductFactory) },
            { typeof(Order), typeof(OrderFactory) }
        };
    }

    public IEntityFactory<T> GetFactory<T>() where T : class, IEntity
    {
        var entityType = typeof(T);
        
        if (!_factoryMappings.ContainsKey(entityType))
        {
            throw new InvalidOperationException($"No factory registered for entity type {entityType.Name}");
        }

        var factoryType = _factoryMappings[entityType];
        var factory = _serviceProvider.GetService(factoryType) as IEntityFactory<T>;

        if (factory == null)
        {
            throw new InvalidOperationException($"Failed to resolve factory for entity type {entityType.Name}");
        }

        return factory;
    }

    public bool CanCreateEntity<T>() where T : class, IEntity
    {
        var entityType = typeof(T);
        return _factoryMappings.ContainsKey(entityType);
    }
}