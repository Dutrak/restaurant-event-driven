using Microsoft.EntityFrameworkCore;

using Restaurant.API.Modules.Analytics.Infrastructure;
using Restaurant.API.Modules.Menu.Infrastructure;
using Restaurant.API.Modules.Orders.Infrastructure;

namespace Restaurant.API.Extensions;

public static class MiddlewareExtensions {
    public static async Task UseApplicationVisuals(this WebApplication app) {
        if (app.Environment.IsDevelopment()) {
            app.MapOpenApi();
            app.UseSwaggerUI(options => {
                options.SwaggerEndpoint("/openapi/v1.json", "RestaurantApp v1");
            });

            await app.ApplyMigrationsAsync();
        }
    }

    private static async Task ApplyMigrationsAsync(this WebApplication app) {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var contexts = new List<DbContext>
        {
            services.GetRequiredService<MenuDbContext>(),
            services.GetRequiredService<OrderDbContext>(),
            services.GetRequiredService<AnalyticsDbContext>()
        };

        foreach (var context in contexts) {
            await context.Database.MigrateAsync();
        }
    }
}
