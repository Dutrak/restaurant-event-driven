using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.API.Modules.Menu.Domain.Entities;

[Table("categories", Schema = "menu")]
public class Category {
    [Key, Column("id")]
    public Guid Id { get; private set; }

    [Required, MaxLength(50), Column("name")]
    public string Name { get; private set; } = string.Empty;

    [Column("display_order")]
    public int DisplayOrder { get; private set; }

    [Column("is_active")]
    public bool IsActive { get; private set; } = true;

    // Relacionamento com produtos
    private readonly List<Product> _products = [];
    public virtual IReadOnlyCollection<Product> Products => _products.AsReadOnly();

    private Category() { }

    public Category(string name, int displayOrder) {
        Id = Guid.NewGuid();
        Name = name;
        DisplayOrder = displayOrder;
    }

    public void UpdateName(string newName) => Name = newName;
    public void ChangeOrder(int newOrder) => DisplayOrder = newOrder;
    public void ToggleActive() => IsActive = !IsActive;
}
