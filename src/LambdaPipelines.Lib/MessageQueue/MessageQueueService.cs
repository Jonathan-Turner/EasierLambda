using System.Text.Json;
using Amazon.SQS;
using Amazon.SQS.Model;
using Microsoft.Extensions.Configuration;

namespace OMSIntegration.Lib.MessageQueue;

public class MessageQueueService(IConfiguration _configuration, IAmazonSQS _sqsClient) : IMessageQueueService
{
    private readonly string _baseQueueUrl = _configuration.GetValue<string>("AwsSqs:BaseQueueUrl")
            ?? throw new InvalidOperationException("Required configuration 'AwsSqs:BaseQueueUrl' not found.");

    public async Task SendMessageAsync<TPayload>(string queueName, TPayload payload, int timeoutInMilliseconds = 0)
    {
        var queueUrl = $"{_baseQueueUrl}/{queueName}";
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
