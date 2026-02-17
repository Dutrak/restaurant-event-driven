namespace Restaurant.API.Modules.Orders.Domain.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

[Table("order_items", Schema = "orders")]
public class OrderItem {
    [Key, Column("id")]
    public Guid Id { get; private set; }

    [Column("order_id")]
    public Guid OrderId { get; private set; }

    [Required, Column("product_id")]
    public Guid ProductId { get; private set; }

    [Required, MaxLength(100), Column("product_name")]
    public string ProductName { get; private set; } = string.Empty;

    [Precision(18, 2), Column("unit_price")]
    public decimal UnitPrice { get; private set; }

    [Column("quantity")]
    public int Quantity { get; private set; }

    private OrderItem() { }

    public OrderItem(Guid orderId, Guid productId, string productName, decimal unitPrice, int quantity) {
        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
