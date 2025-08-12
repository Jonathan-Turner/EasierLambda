using Amazon.Lambda.APIGatewayEvents;
using Amazon.SQS;
using Amazon.SQS.Model;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace OMSIntegration.Lambda.Localstack;

// This class is a bridge between an API Gateway event and an SQS queue
// In real AWS this isn't necessary and we can use the API Gateway to directly send messages to SQS
// but apparently this configuration is not supported in LocalStack
// This should never be used for real lambdas, which is why I put it in its own folder
public class LocalstackOnlyApiToSqsBridgeLambda
{
    private readonly AmazonSQSClient _sqsClient;
    private readonly IConfiguration _configuration;
    private static readonly string _environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")?.ToLower()
        ?? throw new InvalidOperationException("ASPNETCORE_ENVIRONMENT is not set or is null.");

    public LocalstackOnlyApiToSqsBridgeLambda()
    {
        // Dynamically determine the environment
        Console.WriteLine($"ASPNETCORE_ENVIRONMENT: {_environment}");
        if (_environment != "docker" && _environment != "localdev")
        {
            throw new InvalidOperationException($"Unsupported environment: {_environment}. This lambda is only intended to run in 'docker' or 'localdev' environments.");
        }

        // Load configuration from appsettings.json
        _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{_environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        // Configure the SQS client for the appropriate environment
        var serviceUrl = _configuration["AWS:ServiceURL"]
            ?? throw new InvalidOperationException("AWS:ServiceURL is not configured or is null.");

        _sqsClient = new AmazonSQSClient(
            new Amazon.Runtime.BasicAWSCredentials(
                _configuration["AWS:AccessKey"],
                _configuration["AWS:SecretKey"]
            ),
            new AmazonSQSConfig
            {
                ServiceURL = serviceUrl,
                UseHttp = bool.Parse(_configuration["AWS:UseHttp"] ?? throw new InvalidOperationException("AWS:UseHttp configuration is missing")),
            });
    }

    public async Task<APIGatewayProxyResponse> HandleApiGatewayEventAsync(APIGatewayProxyRequest request)
    {
        Console.WriteLine($"Received API Gateway event: {JsonSerializer.Serialize(request)}");

        try
        {
            // Try to get the body from the request, or fallback to the raw event
            string body = request.Body;
            if (string.IsNullOrEmpty(body))
            {
                // Try to extract from the request itself (for LocalStack quirks)
                var raw = JsonSerializer.Serialize(request);
                Console.WriteLine($"Request.Body is null or empty. Using raw event: {raw}");
                body = raw;
            }

            if (string.IsNullOrEmpty(body))
            {
                throw new InvalidOperationException("Request body is missing.");
            }

            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("queue", out var queueProp))
            {
                throw new InvalidOperationException("Missing 'queue' property in request body.");
            }

            var queueName = queueProp.GetString();
            if (string.IsNullOrEmpty(queueName))
            {
                throw new InvalidOperationException("Queue name is empty.");
            }

            var payload = doc.RootElement.TryGetProperty("payload", out var payloadProp)
                ? payloadProp.GetRawText()
                : body; // fallback: send whole body

            var queueUrlResponse = await _sqsClient.GetQueueUrlAsync($"rpa-for-oms_{queueName}");
            Console.WriteLine($"Inferred queue URL: {queueUrlResponse.QueueUrl}");

            Console.WriteLine($"Attempting to send message to queue: {queueName}");
            Console.WriteLine($"Message body: {payload}");

            var sendMessageRequest = new SendMessageRequest
            {
                QueueUrl = queueUrlResponse.QueueUrl,
                MessageBody = payload
            };
            await _sqsClient.SendMessageAsync(sendMessageRequest);

            Console.WriteLine($"Message successfully sent to queue: {queueName}");

            return new APIGatewayProxyResponse
            {
                StatusCode = 200,
                Body = "Message successfully sent to SQS."
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing API Gateway event: {ex.Message}");
            return new APIGatewayProxyResponse
            {
                StatusCode = 500,
                Body = $"Error: {ex.Message}"
            };
        }
    }

    private string InferQueueNameFromPath(string path) => path.Trim('/').Split('/').Last();
}
