namespace RemittanceProcessor.Application.Interfaces;

public interface IMessageBus
{
    Task PublishAsync(string queue, string message);
}
