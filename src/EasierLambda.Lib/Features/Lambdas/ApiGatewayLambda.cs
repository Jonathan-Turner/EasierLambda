using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;
using Amazon.Lambda.APIGatewayEvents;
using EasierLambda.Lib.Features.Payloads;
using Microsoft.Extensions.Logging;

namespace EasierLambda.Lib.Features.Lambdas;

public abstract class ApiGatewayLambda<TPayload> : LambdaBase<TPayload>
    where TPayload : LambdaPayloadBase
{
    public override LambdaType LambdaType => LambdaType.ApiGateway;

    public async Task<APIGatewayProxyResponse> HandleApiGatewayLambdaEventAsync(APIGatewayProxyRequest lambdaEvent)
    {
        Logger.LogDebug("Handling {LambdaType} event with payload {Payload}", LambdaType, JsonSerializer.Serialize(lambdaEvent));

        try
        {
            var payload = GetEventPayload(lambdaEvent);
            payload.Validate();
            await ProcessMessageAsync(payload);

            Logger.LogDebug("Lambda processed successfully");

            return new APIGatewayProxyResponse
            {
                StatusCode = 200,
                Body = "Success",
            };
        }
        catch (ValidationException ex)
        {
            Logger.LogWarning(ex, "Validation failed for API Gateway request: {RequestBody}", lambdaEvent.Body);

            return new APIGatewayProxyResponse
            {
                StatusCode = 400,
                Body = $"Validation Error: {ex.Message}",
            };
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to process API Gateway request with body: {RequestBody}", lambdaEvent.Body);

            return new APIGatewayProxyResponse
            {
                StatusCode = 500,
                Body = "Unexpected error: " + ex.Message,
            };
        }
    }

    public TPayload GetEventPayload(APIGatewayProxyRequest request)
    {
        var body = string.IsNullOrEmpty(request.Body) ? "{}" : request.Body;

        var anonymousPayload = JsonNode.Parse(body) as JsonObject ?? [];

        UpdatePayloadWithQueryStringParameters(anonymousPayload, request.QueryStringParameters);

        return JsonSerializer.Deserialize<TPayload>(anonymousPayload.ToJsonString())
            ?? throw new InvalidOperationException($"Failed to deserialize JsonObject into {typeof(TPayload).Name}: {body}");
    }

    public void UpdatePayloadWithQueryStringParameters(JsonObject payloadObject, IDictionary<string, string>? queryStringParameters)
    {
        if (queryStringParameters == null) { return; }

        foreach (var parameter in queryStringParameters)
        {
            payloadObject[parameter.Key] = parameter.Value;
        }
    }
}
