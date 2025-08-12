using Amazon.Lambda.APIGatewayEvents;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.ComponentModel.DataAnnotations;
using OMSIntegration.Lib.Payloads;
using Microsoft.Extensions.Logging;

namespace OMSIntegration.Lib.Lambdas;

public abstract class ApiGatewayLambda<TPayload> : LambdaBase<TPayload>
    where TPayload : LambdaPayloadBase
{
    private readonly ILogger<ApiGatewayLambda<TPayload>> _logger;

    protected ApiGatewayLambda()
    {
        _logger = ResolveService<ILogger<ApiGatewayLambda<TPayload>>>();
    }

    public override LambdaType LambdaType => LambdaType.ApiGateway;

    public async Task<APIGatewayProxyResponse> HandleApiGatewayLambdaEventAsync(APIGatewayProxyRequest lambdaEvent)
    {
        _logger.LogDebug("Handling {LambdaType} event with payload {Payload}", LambdaType, JsonSerializer.Serialize(lambdaEvent));

        try
        {
            var payload = GetEventPayload(lambdaEvent);
            payload.Validate();
            await ProcessMessageAsync(payload);

            _logger.LogDebug("Lamba processed successfully");

            return new APIGatewayProxyResponse
            {
                StatusCode = 200,
                Body = "Success",
            };
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation failed for API Gateway request: {RequestBody}", lambdaEvent.Body);

            return new APIGatewayProxyResponse
            {
                StatusCode = 400,
                Body = $"Validation Error: {ex.Message}",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process API Gateway request with body: {RequestBody}", lambdaEvent.Body);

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
