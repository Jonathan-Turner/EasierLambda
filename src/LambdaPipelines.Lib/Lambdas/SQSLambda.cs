using Amazon.Lambda.SQSEvents;
using Amazon.XRay.Recorder.Core;
using Microsoft.Extensions.Logging;
using OMSIntegration.Lib.Payloads;
using System.Text.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace OMSIntegration.Lib.Lambdas;

public abstract class SQSLambda<TPayload> : LambdaBase<TPayload>
    where TPayload : LambdaPayloadBase
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected string? XrayTraceId = null;

    public override LambdaType LambdaType => LambdaType.SQS;

    // Lambda Function entry point
    public async Task<SQSBatchResponse> HandleSQSLambdaEventAsync(SQSEvent lambdaEvent)
    {
        XrayTraceId = Environment.GetEnvironmentVariable("_X_AMZN_TRACE_ID");
        using (Logger.BeginScope(new Dictionary<string, object> { ["TraceId"] = XrayTraceId ?? string.Empty }))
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
        var payload = JsonSerializer.Deserialize<TPayload>(message.Body, _jsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize SQS message body into {typeof(TPayload).Name}: {message.Body}");

        return Task.FromResult<IEnumerable<TPayload>>(new[] { payload });
    }

    // TODO: Added this to help with per lambda setup of Xray annotations, but its not working yet.
    public virtual Task PreLambdaSetup(TPayload payload) => Task.CompletedTask;

    public virtual Task PostLambdaCleanupAsync() => Task.CompletedTask;
}
