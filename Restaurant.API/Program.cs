using Restaurant.API.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddApplicationServices();
builder.Services.AddControllers();

WebApplication app = builder.Build();
app.MapDefaultEndpoints();
await app.UseApplicationVisuals();
app.UseHttpsRedirection();
app.MapControllers();

await app.RunAsync();
