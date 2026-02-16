using MassTransit;

using Microsoft.EntityFrameworkCore;

using Restaurant.Services.Order.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// 1. Configurar o PostgreSQL
builder.Services.AddDbContext<OrderDbContext>(options => {
    options.UseNpgsql(builder.Configuration.GetConnectionString("OrderDb"));
});

builder.Services.AddMassTransit(x => {
    x.AddEntityFrameworkOutbox<OrderDbContext>(o => {
        o.UsePostgres();
        o.UseBusOutbox();
    });

    x.UsingRabbitMq((context, cfg) => {
        // Pega a string de conexão "messaging" injetada pelo Aspire
        var rabbitConnString = builder.Configuration.GetConnectionString("messaging");

        // Configura o host usando a string completa (amqp://user:pass@host:port)
        cfg.Host(rabbitConnString);

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    using (var scope = app.Services.CreateScope()) {
        var dbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

        // Tentativa manual de retry
        for (int i = 0; i < 10; i++) // Tenta 10 vezes
        {
            try {
                await dbContext.Database.MigrateAsync();
                break; // Se funcionou, sai do loop
            }
            catch (Npgsql.NpgsqlException) {
                if (i == 9) throw; // Se foi a última tentativa, estoura o erro
                Console.WriteLine($"Banco indisponível. Tentando novamente em 5s... ({i + 1}/10)");
                await Task.Delay(5000); // Espera 5 segundos
            }
        }
    }
}

app.MapControllers();
app.Run();
