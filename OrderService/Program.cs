using Fulfillment.Shared;
using OrderService.Services;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var bootstrap = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092";

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton(_ => new KafkaPublisher(bootstrap));
builder.Services.AddSingleton(_ => new KafkaSubscriber(bootstrap));
builder.Services.AddSingleton(_ => new ConcurrentDictionary<Guid, FulfillmentEvent>());

builder.Services.AddScoped<IOrderManagementService, OrderManagementService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
