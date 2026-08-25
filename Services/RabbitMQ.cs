using System.Text;
using System.Text.Json;
using menssageria.Interfaces;
using RabbitMQ.Client;

namespace menssageria.Services;

public class RabbitMQService : IRabbitMQ
{

  public async Task<ConnectionFactory> Connection()
  {
    ConnectionFactory factory = new ConnectionFactory { HostName = "localhost" };
    // using var connection = await factory.CreateConnectionAsync();
    return factory;
  }

  public async Task PublishAsync<T>(string queueName, T message)
  {
    ConnectionFactory factory = await Connection();

    await using IConnection connection = await factory.CreateConnectionAsync();
    await using IChannel channel = await connection.CreateChannelAsync();

    await channel.QueueDeclareAsync(
      queue: queueName,
      durable: true,
      autoDelete: true,
      exclusive: false,
      arguments: null
    );

    string json = JsonSerializer.Serialize(message);
    byte[] body = Encoding.UTF8.GetBytes(json);

    await channel.BasicPublishAsync(
      exchange: "",
      routingKey: queueName,
      body: body
    );
  }

}