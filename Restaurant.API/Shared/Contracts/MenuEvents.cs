namespace Restaurant.API.Shared.Contracts;

/// <summary>
/// Disparado quando o preço de um produto é alterado.
/// Útil para o Analytics rastrear o histórico de preços ao longo do tempo.
/// </summary>
public record ProductPriceChanged(
    Guid ProductId,
    decimal OldPrice,
    decimal NewPrice,
    DateTime UpdatedAt
);

/// <summary>
/// Disparado quando um produto é ativado ou desativado (ex: acabou o stock).
/// Pode ser usado para atualizar o Frontend em tempo real via SignalR.
/// </summary>
public record ProductAvailabilityChanged(
    Guid ProductId,
    bool IsAvailable,
    DateTime UpdatedAt
);

/// <summary>
/// Disparado quando um novo produto é adicionado ao cardápio.
/// </summary>
public record ProductCreated(
    Guid ProductId,
    string Name,
    decimal BasePrice,
    Guid CategoryId
);
