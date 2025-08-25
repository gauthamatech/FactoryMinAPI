using Microsoft.EntityFrameworkCore;
using FactoryMinApi.Data;
using FactoryMinApi.DTOs;
using FactoryMinApi.Models;
using FactoryMinApi.Interfaces;

namespace FactoryMinApi.Endpoints;

public static class OrderEndpoints
{
    public static void MapOrderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/orders").WithTags("Orders");
        
        group.MapGet("/", GetAllOrders);
        group.MapGet("/{id:int}", GetOrderById);
        group.MapPost("/", CreateOrder);
        group.MapPut("/{id:int}", UpdateOrder);
        group.MapDelete("/{id:int}", DeleteOrder);
        group.MapGet("/customer/{customerEmail}", GetOrdersByCustomer);
    }
    
    private static async Task<IResult> GetAllOrders(ApplicationDbContext context)
    {
        var orders = await context.Orders
            .Include(o => o.Product)
            .Select(o => new OrderDto(
                o.Id,
                o.CustomerName,
                o.CustomerEmail,
                o.ProductId,
                o.Product.Name,
                o.Quantity,
                o.UnitPrice,
                o.TotalAmount,
                o.Status
            ))
            .ToListAsync();
        return Results.Ok(orders);
    }
    
    private static async Task<IResult> GetOrderById(int id, ApplicationDbContext context)
    {
        var order = await context.Orders
            .Include(o => o.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        
        if (order == null)
            return Results.NotFound();
        
        var orderDto = new OrderDto(
            order.Id,
            order.CustomerName,
            order.CustomerEmail,
            order.ProductId,
            order.Product.Name,
            order.Quantity,
            order.UnitPrice,
            order.TotalAmount,
            order.Status
        );
        
        return Results.Ok(orderDto);
    }
    
    private static async Task<IResult> CreateOrder(
        CreateOrderDto dto, 
        ApplicationDbContext context,
        IEntityFactoryProvider factoryProvider)
    {
        try
        {
            var factory = factoryProvider.GetFactory<Order>();
            var order = await factory.CreateEntityAsync(dto);
            
            if (!factory.ValidateEntity(order))
            {
                return Results.BadRequest("Invalid order data");
            }
            
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            
            var product = await context.Products.FindAsync(order.ProductId);
            var orderDto = new OrderDto(
                order.Id,
                order.CustomerName,
                order.CustomerEmail,
                order.ProductId,
                product!.Name,
                order.Quantity,
                order.UnitPrice,
                order.TotalAmount,
                order.Status
            );
            
            return Results.Created($"/api/orders/{order.Id}", orderDto);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }
    
    private static async Task<IResult> UpdateOrder(
        int id, 
        UpdateOrderDto dto, 
        ApplicationDbContext context,
        IEntityFactoryProvider factoryProvider)
    {
        var existingOrder = await context.Orders
            .Include(o => o.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        
        if (existingOrder == null)
            return Results.NotFound();
        
        try
        {
            var factory = factoryProvider.GetFactory<Order>();
            var updatedOrder = await factory.CreateEntityAsync(dto);
            
            if (!factory.ValidateEntity(updatedOrder))
            {
                return Results.BadRequest("Invalid order data");
            }
            
            existingOrder.CustomerName = updatedOrder.CustomerName;
            existingOrder.CustomerEmail = updatedOrder.CustomerEmail;
            existingOrder.ProductId = updatedOrder.ProductId;
            existingOrder.Quantity = updatedOrder.Quantity;
            existingOrder.UnitPrice = updatedOrder.UnitPrice;
            existingOrder.TotalAmount = updatedOrder.TotalAmount;
            existingOrder.Status = updatedOrder.Status;
            
            await context.SaveChangesAsync();
            
            if (existingOrder.ProductId != dto.ProductId)
            {
                await context.Entry(existingOrder).Reference(o => o.Product).LoadAsync();
            }
            
            var orderDto = new OrderDto(
                existingOrder.Id,
                existingOrder.CustomerName,
                existingOrder.CustomerEmail,
                existingOrder.ProductId,
                existingOrder.Product.Name,
                existingOrder.Quantity,
                existingOrder.UnitPrice,
                existingOrder.TotalAmount,
                existingOrder.Status
            );
            
            return Results.Ok(orderDto);
        }
        catch (Exception ex)
        {
            return Results.BadRequest(ex.Message);
        }
    }
    
    private static async Task<IResult> DeleteOrder(int id, ApplicationDbContext context)
    {
        var order = await context.Orders.FindAsync(id);
        if (order == null)
            return Results.NotFound();
        
        context.Orders.Remove(order);
        await context.SaveChangesAsync();
        
        return Results.NoContent();
    }
    
    private static async Task<IResult> GetOrdersByCustomer(string customerEmail, ApplicationDbContext context)
    {
        var orders = await context.Orders
            .Include(o => o.Product)
            .Where(o => o.CustomerEmail == customerEmail)
            .Select(o => new OrderDto(
                o.Id,
                o.CustomerName,
                o.CustomerEmail,
                o.ProductId,
                o.Product.Name,
                o.Quantity,
                o.UnitPrice,
                o.TotalAmount,
                o.Status
            ))
            .ToListAsync();
        return Results.Ok(orders);
    }
}