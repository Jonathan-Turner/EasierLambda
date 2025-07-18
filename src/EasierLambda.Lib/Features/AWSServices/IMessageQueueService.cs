namespace EasierLambda.Lib.Features.AWSServices;

public interface IMessageQueueService
{
    Task SendMessageAsync<TPayload>(string baseQueueUrl, string queueName, TPayload payload, int timeoutInMilliseconds = 30000);
}
