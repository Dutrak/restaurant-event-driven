namespace Restaurant.API.Shared.Contracts;

/// <summary>
/// Disparado quando um novo pedido é finalizado pelo cliente.
/// É o gatilho para o módulo de Analytics atualizar o faturamento.
/// </summary>
public record OrderPlaced(
    Guid OrderId,
    string CustomerPhone,
    decimal TotalAmount,
    DateTime CreatedAt,
    List<OrderItemContract> Items
);

/// <summary>
/// Contrato simplificado do item para transporte entre módulos (Snapshot).
/// </summary>
public record OrderItemContract(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity
);

/// <summary>
/// Disparado sempre que o status de um pedido é alterado (ex: de Pendente para Preparando).
/// Útil para notificações em tempo real e auditoria.
/// </summary>
public record OrderStatusChanged(
    Guid OrderId,
    string CustomerPhone,
    string NewStatus,
    string PreviousStatus,
    DateTime ChangedAt
);
