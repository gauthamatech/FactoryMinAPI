using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FactoryMinApi.Interfaces;

namespace FactoryMinApi.Models;

public class Category : IEntity
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    // Navigation property
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}