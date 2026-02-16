namespace Restaurant.Services.Order.Controllers;

using MassTransit;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Restaurant.Services.Order.Entities;
using Restaurant.Services.Order.Infrastructure;
using Restaurant.Shared.Contracts;

public record CreateOrderRequest(string Phone, decimal Amount);

[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase {
    private readonly OrderDbContext _context;
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderController(OrderDbContext context, IPublishEndpoint publishEndpoint) {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request) {
        // 1. Criar a entidade no domínio
        var newOrder = new Order {
            Id = Guid.NewGuid(),
            CustomerPhone = request.Phone,
            TotalAmount = request.Amount,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        // 2. Adicionar ao EF Core (mas não salva ainda)
        _context.Orders.Add(newOrder);

        // 3. Publicar o Evento (Integration Event)
        // O MassTransit vai interceptar isso e salvar na tabela de Outbox na mesma transação abaixo
        await _publishEndpoint.Publish(new OrderPlaced(
            newOrder.Id,
            newOrder.CustomerPhone,
            newOrder.TotalAmount,
            [],
            DateTime.UtcNow
        ));


        // Simulate delay of 10 seconds
        await Task.Delay(10000);

        // 4. Salvar tudo atomicamente (Pedido + Evento na tabela Outbox)
        await _context.SaveChangesAsync();

        return Ok(new { OrderId = newOrder.Id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllOrders() {
        var orders = await _context.Orders.ToListAsync();

        return Ok(orders);
    }
}
