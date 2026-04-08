using RemittanceProcessor.Worker;
using Polly;
using RemittanceProcessor.Application.Interfaces;
using RemittanceProcessor.Infrastructure.Messaging;
using RemittanceProcessor.Infrastructure.Repositories;

var builder = Host.CreateApplicationBuilder(args);

// HttpClient + Retry
builder.Services.AddHttpClient<IntegrationWorker>()
    .AddPolicyHandler(Policy<HttpResponseMessage>
        .Handle<HttpRequestException>()
        .OrResult(r => !r.IsSuccessStatusCode)
        .WaitAndRetryAsync(3, retry =>
            TimeSpan.FromSeconds(Math.Pow(2, retry))));

// outros serviços
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IMessageBus, RabbitMqService>();
builder.Services.AddHostedService<Worker>();
builder.Services.AddHostedService<IntegrationWorker>();

var host = builder.Build();
host.Run();
