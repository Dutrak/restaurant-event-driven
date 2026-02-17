using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace Restaurant.API.Modules.Menu.Domain.Entities;

[Table("products", Schema = "menu")]
public class Product {
    [Key, Column("id")]
    public Guid Id { get; private set; }

    [Required, MaxLength(100), Column("name")]
    public string Name { get; private set; } = string.Empty;

    [MaxLength(500), Column("description")]
    public string Description { get; private set; } = string.Empty;

    [Precision(18, 2), Column("price")]
    public decimal Price { get; private set; }

    [Column("is_available")]
    public bool IsAvailable { get; private set; } = true;

    [Required, Column("category_id")]
    public Guid CategoryId { get; private set; }

    // Construtor privado para o EF
    private Product() { }

    public Product(string name, decimal price, Guid categoryId) {
        Id = Guid.NewGuid();
        UpdateDetails(name, price);
        CategoryId = categoryId;
    }

    public void UpdateDetails(string name, decimal price) {
        if (price < 0) throw new ArgumentException("Preço não pode ser negativo.");
        Name = name;
        Price = price;
    }

    public void SetAvailability(bool available) {
        IsAvailable = available;
    }
}
