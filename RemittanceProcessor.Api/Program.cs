using RemittanceProcessor.Application.Interfaces;
using RemittanceProcessor.Infrastructure.Data;
using RemittanceProcessor.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<IMessageBus, RabbitMqService>();

var app = builder.Build();

app.MapPost("/upload", async (IFormFile file, IMessageBus bus) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest("Arquivo inválido");

    using var reader = new StreamReader(file.OpenReadStream());
    var content = await reader.ReadToEndAsync();

    await bus.PublishAsync("file-processing", content);

    return Results.Ok("Arquivo recebido com sucesso");
});

app.Run();
