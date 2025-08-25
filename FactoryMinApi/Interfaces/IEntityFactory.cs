namespace FactoryMinApi.Interfaces;

/// <summary>
/// Abstract factory interface for creating entities
/// </summary>
public interface IEntityFactory<T> where T : class, IEntity
{
    T CreateEntity();
    T CreateEntity(object parameters);
    Task<T> CreateEntityAsync(object parameters);
    bool ValidateEntity(T entity);
}