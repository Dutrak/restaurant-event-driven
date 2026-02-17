using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Restaurant.API.Modules.Orders.Domain.Enums;

namespace Restaurant.API.Modules.Orders.Domain.Entities;

[Table("order_status_history", Schema = "orders")]
public class OrderStatusHistory {
    [Key, Column("id")]
    public Guid Id { get; private set; }

    [Required, Column("order_id")]
    public Guid OrderId { get; private set; }

    [Required, Column("status")]
    public OrderStatus Status { get; private set; }

    [Required, Column("changed_at")]
    public DateTime ChangedAt { get; private set; }

    [Column("notes")]
    public string? Notes { get; private set; }

    private OrderStatusHistory() { }

    public OrderStatusHistory(Guid orderId, OrderStatus status, string? notes = null) {
        Id = Guid.NewGuid();
        OrderId = orderId;
        Status = status;
        ChangedAt = DateTime.UtcNow;
        Notes = notes;
    }
}
