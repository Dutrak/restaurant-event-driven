namespace Restaurant.Shared.Contracts;

public record OrderItemDto(Guid ProductId, string Name, decimal Price, int Quantity);

public record OrderPlaced(
    Guid OrderId,
    string CustomerPhone,
    decimal TotalAmount,
    List<OrderItemDto> Items,
    DateTime Timestamp
);
