using Amazon.SQS;
using Amazon.SQS.Model;

namespace EasierLambda.Lib.Features.AWSServices;

public class MessageQueueService(IAmazonSQS _sqsClient) : IMessageQueueService
{
    public async Task SendMessageAsync<TPayload>(string baseQueueUrl, string queueName, TPayload payload, int timeoutInMilliseconds = 30000)
    {
        var queueUrl = $"{baseQueueUrl}/{queueName}";
        var messageBody = JsonSerializer.Serialize(payload);

        var sendMessageRequest = new SendMessageRequest
        {
            QueueUrl = queueUrl,
            MessageBody = messageBody
        };

        using var cts = new CancellationTokenSource(timeoutInMilliseconds);

        await _sqsClient.SendMessageAsync(sendMessageRequest, cts.Token);
    }
}
