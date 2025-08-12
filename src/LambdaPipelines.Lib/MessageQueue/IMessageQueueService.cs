namespace OMSIntegration.Lib.MessageQueue;

public interface IMessageQueueService
{
    Task SendMessageAsync<TPayload>(string queueName, TPayload payload, int timeoutInMilliseconds = 30000);
}
