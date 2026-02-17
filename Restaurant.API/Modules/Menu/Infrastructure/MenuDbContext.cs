namespace Restaurant.API.Modules.Menu.Infrastructure;

using Microsoft.EntityFrameworkCore;

using Restaurant.API.Modules.Menu.Domain.Entities;

public class MenuDbContext(DbContextOptions<MenuDbContext> options) : DbContext(options) {
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.HasDefaultSchema("menu"); // Tudo deste módulo vai para o schema 'menu'
        base.OnModelCreating(modelBuilder);
    }
}
