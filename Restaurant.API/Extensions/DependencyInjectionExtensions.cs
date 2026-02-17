using MassTransit;

using Microsoft.EntityFrameworkCore;

using Restaurant.API.Modules.Analytics.Infrastructure;
using Restaurant.API.Modules.Menu.Infrastructure;
using Restaurant.API.Modules.Orders.Infrastructure;

namespace Restaurant.API.Extensions;

public static class DependencyInjectionExtensions {
    public static IHostApplicationBuilder AddApplicationServices(this IHostApplicationBuilder builder) {
        builder.AddDatabaseConfiguration();
        builder.AddMessagingConfiguration();
        builder.AddApiDocumentation();

        return builder;
    }

    private static void AddDatabaseConfiguration(this IHostApplicationBuilder builder) {
        // Registro dos contextos apontando para a string de conexão do Aspire
        builder.AddNpgsqlDbContext<MenuDbContext>("restaurantdb");
        builder.AddNpgsqlDbContext<OrderDbContext>("restaurantdb");
        builder.AddNpgsqlDbContext<AnalyticsDbContext>("restaurantdb");
    }

    private static void AddMessagingConfiguration(this IHostApplicationBuilder builder) {
        builder.Services.AddMassTransit(x => {
            x.AddConsumers(typeof(Program).Assembly);

            x.AddEntityFrameworkOutbox<OrderDbContext>(o => {
                o.UsePostgres();
                o.UseBusOutbox();
            });

            x.SetKebabCaseEndpointNameFormatter();

            x.UsingRabbitMq((context, cfg) => {
                var connectionString = builder.Configuration.GetConnectionString("messaging");
                cfg.Host(connectionString);
                cfg.ConfigureEndpoints(context);
            });
        });
    }

    private static void AddApiDocumentation(this IHostApplicationBuilder builder) {
        builder.Services.AddOpenApi(options => {
            options.AddDocumentTransformer((document, context, cancellationToken) => {
                document.Info.Title = "RestaurantApp API";
                document.Info.Version = "v1";
                document.Info.Description = "Backend para Gestão de Restaurante";
                return Task.CompletedTask;
            });
        });
    }
}
