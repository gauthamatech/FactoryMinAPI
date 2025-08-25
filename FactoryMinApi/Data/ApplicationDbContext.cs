using Microsoft.EntityFrameworkCore;
using FactoryMinApi.Models;

namespace FactoryMinApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
            
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Product)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
            
        // Configure indexes
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.CategoryId);
            
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.ProductId);
            
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.CustomerEmail);
    }
}