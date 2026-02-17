namespace Restaurant.API.Modules.Orders.Infrastructure;

using MassTransit;

using Microsoft.EntityFrameworkCore;

using Restaurant.API.Modules.Orders.Domain.Entities;

public class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options) {
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderStatusHistory> StatusHistory { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {

        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<string>();

        modelBuilder.Entity<OrderStatusHistory>()
            .Property(o => o.Status)
            .HasConversion<string>();

        modelBuilder.HasDefaultSchema("orders");
        base.OnModelCreating(modelBuilder);

        // Configurações do Transactional Outbox do MassTransit
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}
