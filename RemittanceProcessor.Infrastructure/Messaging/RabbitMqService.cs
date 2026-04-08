using RabbitMQ.Client;
using RemittanceProcessor.Application.Interfaces;
using System.Text;

namespace RemittanceProcessor.Infrastructure.Messaging
{
    public class RabbitMqService : IMessageBus
    {
        public Task PublishAsync(string queue, string message)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);

            var body = Encoding.UTF8.GetBytes(message);

            channel.BasicPublish(exchange: "",
                                 routingKey: queue,
                                 basicProperties: null,
                                 body: body);

            return Task.CompletedTask;
        }
    }
}
