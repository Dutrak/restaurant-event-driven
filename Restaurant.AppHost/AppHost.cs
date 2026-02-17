var builder = DistributedApplication.CreateBuilder(args);

var dbUsername = builder.AddParameter("postgresUser", "postgres");
var dbPassword = builder.AddParameter("postgresPass", "postgres", secret: true);

var postgres = builder
    .AddPostgres("postgres")
    .WithUserName(dbUsername)
    .WithPassword(dbPassword)
    .WithHostPort(5432)
    .WithDataVolume("restaurant-data");

var restaurantDb = postgres.AddDatabase("RestaurantDb");
var rabbit = builder.AddRabbitMQ("messaging");

builder.AddProject<Projects.Restaurant_API>("restaurant-api")
       .WithReference(restaurantDb)
       .WithReference(rabbit);

builder.Build().Run();
