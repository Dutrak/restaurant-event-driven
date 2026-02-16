namespace Restaurant.Services.Order.Entities;

public class Order {
    public Guid Id { get; set; }
    public string CustomerPhone { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; }
}
