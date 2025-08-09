using EasierLambda.Lib.Features.Payloads;
using Microsoft.Extensions.Logging;

namespace EasierLambda.Lib.Features.Lambdas;

public abstract class JsonLambda<TPayload> : LambdaBase<TPayload>
    where TPayload : LambdaPayloadBase
{
    public override LambdaType LambdaType => LambdaType.Json;

    // Lambda Function entry point
    public async Task HandleJsonLambdaEventAsync(JsonElement lambdaEvent)
    {
        using (Logger.BeginScope(new Dictionary<string, object> { ["TraceId"] = XrayTraceId }))
        {
            Logger.LogInformation("Starting Json Lambda function: {LambdaType} for xrayTraceId: {XrayTraceId}", LambdaType, XrayTraceId);

            var serializedPayload = JsonSerializer.Serialize(lambdaEvent, JsonOptions);
            Logger.LogDebug("Handling {LambdaType} event with payload {Payload} for xrayTraceId: {XrayTraceId}", LambdaType, serializedPayload, XrayTraceId);

            var payload = GetEventPayload(lambdaEvent);
            payload.Validate();

            await ProcessMessageAsync(payload);

            Logger.LogDebug("Lambda processed successfully for xrayTraceId: {XrayTraceId}", XrayTraceId);
        }
    }

    public TPayload GetEventPayload(JsonElement lambdaEvent)
    {
        return JsonSerializer.Deserialize<TPayload>(lambdaEvent.GetRawText(), JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize JsonElement into {typeof(TPayload).Name}: {lambdaEvent}");
    }
}
