namespace Restaurant.API.Modules.Analytics.Infrastructure;

using Microsoft.EntityFrameworkCore;

using Restaurant.API.Modules.Analytics.Domain.Entities;

public class AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : DbContext(options) {
    public DbSet<DailySalesSummary> DailySales { get; set; }
    public DbSet<ProductRanking> ProductRankings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.HasDefaultSchema("analytics");
        base.OnModelCreating(modelBuilder);
    }
}
