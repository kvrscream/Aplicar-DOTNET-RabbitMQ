using System.Text;
using System.Text.Json;
using menssageria.Interfaces;
using menssageria.Models;
using menssageria.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Service
builder.Services.AddScoped<IRabbitMQ, RabbitMQService>();
builder.Services.AddScoped<IOrderInterface, OrderServices>();


// consumer do RabbitMQ
ConnectionFactory factory = new ConnectionFactory { HostName = "localhost", UserName = "guest", Password = "guest" };
await using IConnection connection = await factory.CreateConnectionAsync();
await using IChannel channel = await connection.CreateChannelAsync();

var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (model, ea) =>
{
    byte[] body = ea.Body.ToArray();
    string json = Encoding.UTF8.GetString(body);
    using var doc = JsonDocument.Parse(json);
    var root = doc.RootElement;

    var order = new OrderModel()
    {

        id = root.GetProperty("id").GetInt32(),
        title = root.GetProperty("title").GetString(),
        status = root.GetProperty("status").GetBoolean(),
        userId = root.GetProperty("userId").GetInt32(),
        created = root.GetProperty("created").GetDateTime(),
    };

    order.updated = DateTime.Now;

    Console.WriteLine($"Pedido processado com sucesso: {order}");
};
await channel.BasicConsumeAsync(queue: "orders", autoAck: false, consumer: consumer);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();


app.Run();
