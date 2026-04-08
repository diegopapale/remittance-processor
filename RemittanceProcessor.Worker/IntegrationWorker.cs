using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RemittanceProcessor.Application.Dto;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace RemittanceProcessor.Worker
{
    public class IntegrationWorker : BackgroundService
    {
        private readonly HttpClient _httpClient;

        public IntegrationWorker(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare("payment-integration", durable: true, exclusive: false, autoDelete: false);

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                var payment = JsonSerializer.Deserialize<PaymentDto>(message);

                if (payment != null)
                {
                    await SendToExternalApi(payment);
                }
            };

            channel.BasicConsume(queue: "payment-integration",
                                 autoAck: true,
                                 consumer: consumer);

            return Task.CompletedTask;
        }

        private async Task SendToExternalApi(PaymentDto payment)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "https://api-externa.com/payments",
                    payment);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[SUCCESS] Payment enviado: {payment.Code}");
                }
                else
                {
                    Console.WriteLine($"[ERROR] Falha ao enviar payment: {payment.Code} - Status: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EXCEPTION] Erro ao enviar payment: {payment.Code} - {ex.Message}");
                throw; // importante para Polly sem isso retry não acontece
            }
        }
    }
}
