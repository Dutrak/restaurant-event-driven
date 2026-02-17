using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

using Restaurant.API.Modules.Orders.Domain.Enums;

namespace Restaurant.API.Modules.Orders.Domain.Entities;

[Table("orders", Schema = "orders")]
public class Order {
    [Key, Column("id")]
    public Guid Id { get; private set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("order_number")]
    public int OrderNumber { get; private set; }

    [Required, MaxLength(20), Column("customer_phone")]
    public string CustomerPhone { get; private set; } = string.Empty;

    [Precision(18, 2), Column("total_amount")]
    public decimal TotalAmount { get; private set; }

    [Required, Column("status")]
    public OrderStatus Status { get; private set; }

    [Required, Column("created_at")]
    public DateTime CreatedAt { get; private set; }

    private readonly List<OrderItem> _items = [];
    public virtual IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private readonly List<OrderStatusHistory> _statusHistory = [];
    public virtual IReadOnlyCollection<OrderStatusHistory> StatusHistory => _statusHistory.AsReadOnly();

    private Order() { }

    public Order(string customerPhone) {
        Id = Guid.NewGuid();
        CustomerPhone = customerPhone;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItem(Guid productId, string name, decimal price, int quantity) {
        if (Status != OrderStatus.Pending) throw new InvalidOperationException("Não pode alterar pedidos já processados.");

        var item = new OrderItem(Id, productId, name, price, quantity);
        _items.Add(item);
        TotalAmount += price * quantity;
    }

    public void MoveToPreparing() {
        if (Status == OrderStatus.Pending) Status = OrderStatus.Preparing;
    }

    public void MarkAsReady() {
        if (Status == OrderStatus.Preparing) Status = OrderStatus.Ready;
    }

    public void ChangeStatus(OrderStatus newStatus, string? note = null) {
        Status = newStatus;
        _statusHistory.Add(new OrderStatusHistory(Id, newStatus, note));
    }
}
