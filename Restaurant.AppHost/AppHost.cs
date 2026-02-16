var builder = DistributedApplication.CreateBuilder(args);

var rabbit = builder.AddRabbitMQ("messaging").WithManagementPlugin(); // Habilita o painel visual (porta 15672)

// 2. Criar o Container do Postgres (Nome do recurso: "postgres")
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("restaurant-data") // Volume para salvar dados entre sessões
    .WithPgAdmin(); // Opcional: interface visual para o banco

// 3. Criar o Banco de Dados específico do Order
var orderDb = postgres.AddDatabase("OrderDb");

// 4. Adicionar o Serviço de Order e injetar as referências
// "Projects" é gerado automaticamente quando você adiciona a referência do projeto
builder.AddProject<Projects.Restaurant_Services_Order>("order-service")
       .WithReference(rabbit)   // Injeta a string de conexão do RabbitMQ
       .WithReference(orderDb); // Injeta a string de conexão do Postgres


builder.Build().Run();
