namespace FactoryMinApi.Interfaces;

/// <summary>
/// Factory provider interface for managing different entity factories
/// </summary>
public interface IEntityFactoryProvider
{
    IEntityFactory<T> GetFactory<T>() where T : class, IEntity;
    bool CanCreateEntity<T>() where T : class, IEntity;
}