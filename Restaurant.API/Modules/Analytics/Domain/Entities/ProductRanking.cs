using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Restaurant.API.Modules.Analytics.Domain.Entities;

[Table("product_ranking", Schema = "analytics")]
public class ProductRanking {
    [Key, Column("product_id")]
    public Guid ProductId { get; private set; }

    [Required, MaxLength(100), Column("product_name")]
    public string ProductName { get; private set; } = string.Empty;

    [Column("total_quantity_sold")]
    public long TotalQuantitySold { get; private set; }

    private ProductRanking() { }

    public ProductRanking(Guid productId, string productName) {
        ProductId = productId;
        ProductName = productName;
    }

    public void AddSales(int quantity) {
        TotalQuantitySold += quantity;
    }
}
