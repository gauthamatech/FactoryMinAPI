# Factory Abstract Pattern - Minimal API Demo

This project demonstrates the implementation of the **Factory Abstract Pattern** in a .NET 9 Minimal API application using Entity Framework Core.

## Architecture Overview

The Factory Abstract Pattern provides an interface for creating families of related objects without specifying their concrete classes. This implementation includes:

### 1. Core Interfaces

- **`IEntity`**: Base interface for all entities
- **`IEntityFactory<T>`**: Generic factory interface for creating entities
- **`IEntityFactoryProvider`**: Factory provider for managing different entity factories

### 2. Concrete Factories

- **`CategoryFactory`**: Creates and validates Category entities
- **`ProductFactory`**: Creates and validates Product entities with category validation
- **`OrderFactory`**: Creates and validates Order entities with product validation

### 3. Factory Provider

- **`EntityFactoryProvider`**: Manages and provides access to different entity factories

## Key Benefits

1. **Separation of Concerns**: Object creation logic is separated from business logic
2. **Extensibility**: Easy to add new entity types without modifying existing code
3. **Validation**: Centralized validation logic in factory classes
4. **Testability**: Factories can be easily mocked for unit testing
5. **Dependency Injection**: Seamlessly integrates with ASP.NET Core DI container

## Project Structure

```
FactoryMinApi/
??? Data/
?   ??? ApplicationDbContext.cs       # Entity Framework DbContext
??? DTOs/
?   ??? CategoryDto.cs               # Category Data Transfer Objects
?   ??? ProductDto.cs                # Product Data Transfer Objects
?   ??? OrderDto.cs                  # Order Data Transfer Objects
??? Endpoints/
?   ??? CategoryEndpoints.cs         # Category API endpoints using factories
?   ??? ProductEndpoints.cs          # Product API endpoints using factories
?   ??? OrderEndpoints.cs            # Order API endpoints using factories
??? Factories/
?   ??? CategoryFactory.cs           # Category entity factory
?   ??? ProductFactory.cs            # Product entity factory
?   ??? OrderFactory.cs              # Order entity factory
?   ??? EntityFactoryProvider.cs     # Factory provider implementation
??? Interfaces/
?   ??? IEntity.cs                   # Base entity interface
?   ??? IEntityFactory.cs            # Generic factory interface
?   ??? IEntityFactoryProvider.cs    # Factory provider interface
??? Models/
?   ??? Category.cs                  # Category entity model
?   ??? Product.cs                   # Product entity model
?   ??? Order.cs                     # Order entity model
??? Program.cs                       # Application entry point with DI setup
??? appsettings.json                 # Configuration file
```

## Usage Examples

### Creating Entities Through Factories

```csharp
// Get factory through dependency injection
var factoryProvider = serviceProvider.GetService<IEntityFactoryProvider>();
var categoryFactory = factoryProvider.GetFactory<Category>();

// Create entity using DTO
var categoryDto = new CreateCategoryDto("Electronics", "Electronic devices");
var category = await categoryFactory.CreateEntityAsync(categoryDto);

// Validate entity
if (categoryFactory.ValidateEntity(category))
{
    // Entity is valid, proceed with saving
}
```

### API Endpoints

The application provides RESTful endpoints for all entities:

#### Categories
- `GET /api/categories` - Get all categories
- `GET /api/categories/{id}` - Get category by ID
- `POST /api/categories` - Create new category
- `PUT /api/categories/{id}` - Update category
- `DELETE /api/categories/{id}` - Delete category

#### Products
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products/category/{categoryId}` - Get products by category
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

#### Orders
- `GET /api/orders` - Get all orders
- `GET /api/orders/{id}` - Get order by ID
- `GET /api/orders/customer/{email}` - Get orders by customer email
- `POST /api/orders` - Create new order
- `PUT /api/orders/{id}` - Update order
- `DELETE /api/orders/{id}` - Delete order

## Configuration

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FactoryMinApi;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

## Running the Application

1. **Install dependencies**:
   ```bash
   dotnet restore
   ```

2. **Update database**:
   ```bash
   dotnet ef database update
   ```

3. **Run the application**:
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**: Navigate to `https://localhost:<port>` (Swagger UI is served at the root)

## Factory Pattern Features

### Async Entity Creation
```csharp
public async Task<Product> CreateEntityAsync(object parameters)
{
    var product = CreateEntity(parameters);
    
    // Async validation - check if category exists
    var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
    if (!categoryExists)
    {
        throw new InvalidOperationException($"Category with ID {product.CategoryId} does not exist");
    }

    return product;
}
```

### Entity Validation
```csharp
public bool ValidateEntity(Product entity)
{
    if (entity == null) return false;
    if (string.IsNullOrWhiteSpace(entity.Name)) return false;
    if (entity.Name.Length > 200) return false;
    if (entity.Price <= 0) return false;
    // Additional validation rules...
    
    return true;
}
```

### Factory Provider
```csharp
public IEntityFactory<T> GetFactory<T>() where T : class, IEntity
{
    var entityType = typeof(T);
    
    if (!_factoryMappings.ContainsKey(entityType))
    {
        throw new InvalidOperationException($"No factory registered for entity type {entityType.Name}");
    }

    return _serviceProvider.GetService(factoryType) as IEntityFactory<T>;
}
```

## Technologies Used

- **.NET 9**: Latest .NET framework
- **ASP.NET Core Minimal APIs**: Lightweight API framework
- **Entity Framework Core**: Object-relational mapping
- **SQL Server**: Database provider
- **Swagger/OpenAPI**: API documentation
- **Dependency Injection**: Built-in DI container

This implementation showcases how the Factory Abstract Pattern can be effectively used in modern .NET applications to create maintainable, testable, and extensible code.