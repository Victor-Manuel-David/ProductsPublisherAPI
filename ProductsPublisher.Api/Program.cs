using Microsoft.OpenApi.Models;
using ProductsPublisher.Application.Publish;
using ProductsPublisher.Application.Services;
using ProductsPublisher.Infrastructure.Http;
using ProductsPublisher.Infrastructure.Messaging;
using Serilog;
using Azure.Messaging.ServiceBus;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));

// Configuración de opciones
builder.Services.Configure<ProductsPublisher.Infrastructure.Config.AuthServerOptions>(
    builder.Configuration.GetSection("AuthServer"));
builder.Services.Configure<ProductsPublisher.Infrastructure.Config.ProductsApiOptions>(
    builder.Configuration.GetSection("ProductsApi"));
builder.Services.Configure<ProductsPublisher.Infrastructure.Config.ServiceBusOptions>(
    builder.Configuration.GetSection("ServiceBus"));

// 1. Registrar ServiceBusClient (usando la connection string del appsettings.json)
builder.Services.AddSingleton<ServiceBusClient>(sp =>
    new ServiceBusClient(builder.Configuration["ServiceBus:ConnectionString"]));

// 2. Registrar HttpClients con sus interfaces
builder.Services.AddHttpClient<IAuthClient, AuthClient>((sp, http) =>
{
    var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ProductsPublisher.Infrastructure.Config.AuthServerOptions>>().Value;
    http.BaseAddress = new Uri(opts.BaseUrl);
});
builder.Services.AddHttpClient<IProductsClient, ProductsClient>((sp, http) =>
{
    var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ProductsPublisher.Infrastructure.Config.ProductsApiOptions>>().Value;
    http.BaseAddress = new Uri(opts.BaseUrl);
});

// 3. Registrar publisher con su interfaz
builder.Services.AddSingleton<IMessagePublisher, ServiceBusPublisher>();

// 4. Caso de uso principal
builder.Services.AddScoped<IPublishProductsUseCase, PublishProductsUseCase>();

// 5. Controllers + Swagger
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ProductsPublisherApi", Version = "v1" });
});

var app = builder.Build();
app.UseSerilogRequestLogging();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
await app.RunAsync();
