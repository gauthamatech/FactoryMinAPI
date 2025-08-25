using FactoryMinApi.Interfaces;
using FactoryMinApi.Models;
using FactoryMinApi.DTOs;
using FactoryMinApi.Data;
using Microsoft.EntityFrameworkCore;

namespace FactoryMinApi.Factories;

public class OrderFactory : IEntityFactory<Order>
{
    private readonly ApplicationDbContext _context;

    public OrderFactory(ApplicationDbContext context)
    {
        _context = context;
    }

    public Order CreateEntity()
    {
        return new Order
        {
            Status = "Pending"
        };
    }

    public Order CreateEntity(object parameters)
    {
        return parameters switch
        {
            CreateOrderDto dto => new Order
            {
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalAmount = dto.Quantity * dto.UnitPrice,
                Status = "Pending"
            },
            UpdateOrderDto dto => new Order
            {
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalAmount = dto.Quantity * dto.UnitPrice,
                Status = dto.Status
            },
            (string customerName, string customerEmail, int productId, int quantity, decimal unitPrice) => new Order
            {
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = unitPrice,
                TotalAmount = quantity * unitPrice,
                Status = "Pending"
            },
            _ => throw new ArgumentException("Invalid parameters for Order creation", nameof(parameters))
        };
    }

    public async Task<Order> CreateEntityAsync(object parameters)
    {
        var order = CreateEntity(parameters);
        
        // Validate that product exists and get current price
        var product = await _context.Products.FindAsync(order.ProductId);
        if (product == null)
        {
            throw new InvalidOperationException($"Product with ID {order.ProductId} does not exist");
        }

        // Optionally update unit price to current product price if not specified
        if (order.UnitPrice == 0)
        {
            order.UnitPrice = product.Price;
            order.TotalAmount = order.Quantity * order.UnitPrice;
        }

        return order;
    }

    public bool ValidateEntity(Order entity)
    {
        if (entity == null) return false;
        if (string.IsNullOrWhiteSpace(entity.CustomerName)) return false;
        if (entity.CustomerName.Length > 200) return false;
        if (string.IsNullOrWhiteSpace(entity.CustomerEmail)) return false;
        if (entity.CustomerEmail.Length > 100) return false;
        if (entity.ProductId <= 0) return false;
        if (entity.Quantity <= 0) return false;
        if (entity.UnitPrice <= 0) return false;
        if (entity.TotalAmount <= 0) return false;
        
        // Validate email format
        try
        {
            var addr = new System.Net.Mail.MailAddress(entity.CustomerEmail);
            if (addr.Address != entity.CustomerEmail) return false;
        }
        catch
        {
            return false;
        }

        return true;
    }
}