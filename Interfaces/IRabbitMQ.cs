using RabbitMQ.Client;

namespace menssageria.Interfaces;

public interface IRabbitMQ
{
  Task<ConnectionFactory> Connection();

  Task PublishAsync<T>(string name, T message);
}