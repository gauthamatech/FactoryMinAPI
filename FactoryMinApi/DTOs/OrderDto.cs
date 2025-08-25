namespace FactoryMinApi.DTOs;

public record OrderDto(int Id, string CustomerName, string CustomerEmail, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal TotalAmount, string Status);
public record CreateOrderDto(string CustomerName, string CustomerEmail, int ProductId, int Quantity, decimal UnitPrice);
public record UpdateOrderDto(string CustomerName, string CustomerEmail, int ProductId, int Quantity, decimal UnitPrice, string Status);