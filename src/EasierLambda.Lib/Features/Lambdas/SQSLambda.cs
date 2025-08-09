using Amazon.Lambda.SQSEvents;
using EasierLambda.Lib.Features.Payloads;
using Microsoft.Extensions.Logging;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EasierLambda.Lib.Features.Lambdas;

public abstract class SQSLambda<TPayload> : LambdaBase<TPayload>
    where TPayload : LambdaPayloadBase
{
    public override LambdaType LambdaType => LambdaType.SQS;

    // Lambda Function entry point
    public async Task<SQSBatchResponse> HandleSQSLambdaEventAsync(SQSEvent lambdaEvent)
    {
        using (Logger.BeginScope(new Dictionary<string, object> { ["TraceId"] = XrayTraceId }))
        {
            Logger.LogInformation("Starting SQS Lambda function: {LambdaType} for xrayTraceId: {XrayTraceId}", LambdaType, XrayTraceId);

            Logger.LogDebug("Handling {LambdaType} event with payload {Payload} for xrayTraceId: {XrayTraceId}",
                LambdaType,
                JsonSerializer.Serialize(lambdaEvent),
                XrayTraceId);

            var sqsBatchResponse = new SQSBatchResponse();
            foreach (var message in lambdaEvent.Records)
            {
                try
                {
                    var eventPayloads = await GetEventPayloadsAsync(message);

                    foreach (var payload in eventPayloads)
                    {
                        payload.Validate();
                        await PreLambdaSetup(payload);
                        await ProcessMessageAsync(payload);
                        await PostLambdaCleanupAsync();
                    }

                    Logger.LogDebug("Successfully processed SQS message with ID: {MessageId} for xrayTraceId: {XrayTraceId}", message.MessageId, XrayTraceId);
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Failed to process SQS message with ID: {MessageId} for xrayTraceId: {XrayTraceId}", message.MessageId, XrayTraceId);

                    sqsBatchResponse.BatchItemFailures.Add(new SQSBatchResponse.BatchItemFailure
                    {
                        ItemIdentifier = message.MessageId
                    });
                }
            }

            return sqsBatchResponse;
        }
    }

    public virtual Task<IEnumerable<TPayload>> GetEventPayloadsAsync(SQSMessage message)
    {
        var payload = JsonSerializer.Deserialize<TPayload>(message.Body, JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize SQS message body into {typeof(TPayload).Name}: {message.Body}");

        return Task.FromResult<IEnumerable<TPayload>>([payload]);
    }

    public virtual Task PreLambdaSetup(TPayload payload) => Task.CompletedTask;

    public virtual Task PostLambdaCleanupAsync() => Task.CompletedTask;
}
