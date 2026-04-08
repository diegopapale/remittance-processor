using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RemittanceProcessor.Application.Parser;
using RemittanceProcessor.Application.Interfaces;
using RemittanceProcessor.Domain;
using System.Text;

namespace RemittanceProcessor.Worker;

public class Worker : BackgroundService
{
    private readonly IPaymentRepository _repository;
    private readonly IMessageBus _messageBus;

    public Worker(IPaymentRepository repository, IMessageBus messageBus)
    {
        _repository = repository;
        _messageBus = messageBus;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory() { HostName = "localhost" };
        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.QueueDeclare("file-processing", durable: true, exclusive: false, autoDelete: false);

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            await ProcessFile(message);
        };

        channel.BasicConsume(queue: "file-processing",
                             autoAck: false,
                             consumer: consumer);

        return Task.CompletedTask;
    }

    private async Task ProcessFile(string content)
    {
        var payments = RemittanceParser.Parse(content);

        // 1. filtrar regras básicas
        var validPayments = payments
            .Where(p => PaymentRules.IsValidAmount(p.Amount))
            .Where(p => PaymentRules.IsValidCnpj(p.Cnpj))
            .ToList();

        var totalFileAmount = validPayments.Sum(p => p.Amount);

        // 2. agrupar por CNPJ
        var grouped = validPayments.GroupBy(p => p.Cnpj);

        foreach (var group in grouped)
        {
            var cnpj = group.Key;
            var groupTotal = group.Sum(p => p.Amount);

            var dbTotal = await _repository.GetTotalByCnpjToday(cnpj);

            var limit = totalFileAmount * 0.3m;

            if (dbTotal + groupTotal > limit)
            {
                // rejeita grupo inteiro
                continue;
            }

            // salva e publica
            foreach (var payment in group)
            {
                await _repository.SaveAsync(payment);

                var message = System.Text.Json.JsonSerializer.Serialize(payment);

                await _messageBus.PublishAsync("payment-integration", message);
            }
        }
    }
}
