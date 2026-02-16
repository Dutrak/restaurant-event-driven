using MassTransit;

using Microsoft.EntityFrameworkCore;

namespace Restaurant.Services.Order.Infrastructure;

public class OrderDbContext : DbContext {
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) {
    }

    // Sua tabela de negócio
    public DbSet<Entities.Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        // Mapeamento da sua entidade Order
        modelBuilder.Entity<Entities.Order>().HasKey(o => o.Id);

        // --- A MÁGICA DO MASSTRANSIT ACONTECE AQUI ---
        // Isso cria as tabelas de Inbox/Outbox no seu banco Postgres
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}
