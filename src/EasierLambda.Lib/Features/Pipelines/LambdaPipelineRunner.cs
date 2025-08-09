using EasierLambda.Lib.Features.Lambdas;
using EasierLambda.Lib.Features.Payloads;

namespace EasierLambda.Lib.Features.Pipelines;

public static class LambdaPipelineRunner
{
    public const string DefaultPipelineConfigurationFilePath = ".lambda-pipeline.json";

    public static async Task Run(string[] args)
    {
        Console.WriteLine("Starting EasierLambda Pipeline Runner...");

        var pipelines = GetPipelineConfiguration(GetConfigurationFilePath(args));
        var pipeline = GetRequestedPipeline(args, pipelines);

        foreach (var entry in pipeline.Entries)
        {
            var lambdaTypeName = entry.LambdaType;
            var lambda = GetLambdaInstance(lambdaTypeName);
            var payloadString = entry.Payload.GetRawText();
            await InvokeSimulation(lambda, lambdaTypeName, payloadString);
        }
    }

    private static List<LambdaPipeline> GetPipelineConfiguration(string configurationFilePath)
    {
        var configPath = Path.IsPathRooted(configurationFilePath)
            ? configurationFilePath
            : Path.Combine(Directory.GetCurrentDirectory(), configurationFilePath);

        if (!File.Exists(configPath))
        {
            throw new FileNotFoundException($"Pipeline configuration file not found: {configPath}");
        }

        Console.WriteLine("Deserializing pipeline configuration...");
        var json = File.ReadAllText(configPath);
        var pipelines = JsonSerializer.Deserialize<List<LambdaPipeline>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("Failed to deserialize pipeline configuration.");

        return pipelines;
    }

    private static LambdaPipeline GetRequestedPipeline(string[] args, List<LambdaPipeline> pipelines)
    {
        if (args.Length < 1)
        {
            throw new Exception("Missing required argument: pipeline name");
        }

        var pipelineName = args[0].ToLowerInvariant();
        return pipelines.Single(p => p.Name.Equals(pipelineName, StringComparison.InvariantCultureIgnoreCase));
    }

    private static string GetConfigurationFilePath(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("No configuration file override specified, using default: " + DefaultPipelineConfigurationFilePath);
            return DefaultPipelineConfigurationFilePath;
        }

        Console.WriteLine("Using configuration file: " + args[1]);
        return args[1];
    }

    private static ILambda GetLambdaInstance(string lambdaTypeName)
    {
        var entryAssembly = System.Reflection.Assembly.GetEntryAssembly() ?? throw new InvalidOperationException("Entry assembly not found.");
        var lambdaTypeFullName = $"{entryAssembly.GetName().Name}.Lambdas.{lambdaTypeName}";
        var lambdaType = entryAssembly.GetType(lambdaTypeFullName)
            ?? throw new Exception($"Lambda type '{lambdaTypeFullName}' not found in assembly '{entryAssembly.GetName().Name}'.");

        var lambda = Activator.CreateInstance(lambdaType) as ILambda
            ?? throw new Exception($"Failed to create instance of lambda '{lambdaTypeName}'.");

        return lambda;
    }

    private static Type GetPayloadType(ILambda lambda, string lambdaName)
    {
        var lambdaType = lambda.GetType();
        var payloadType = (lambdaType.BaseType?.GetGenericArguments().FirstOrDefault())
            ?? throw new InvalidOperationException($"Unable to determine the payload type for lambda '{lambdaName}'.");

        return payloadType;
    }

    private static async Task InvokeSimulation(ILambda lambda, string lambdaName, string payload)
    {
        Console.WriteLine($"Invoking simulation for lambda '{lambdaName}'");
        switch (lambda.LambdaType)
        {
            case LambdaType.Json:
                await InvokeJsonLambda(lambda, lambdaName, payload);
                break;

            default:
                throw new NotSupportedException($"Unsupported LambdaType: {lambda.LambdaType}");
        }
    }

    private static async Task InvokeJsonLambda(ILambda lambda, string lambdaName, string payload)
    {
        var payloadType = GetPayloadType(lambda, lambdaName);
        var simulateJsonMethod = typeof(LambdaPipelineRunner).GetMethod(nameof(SimulateJsonEventAsync),
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var genericSimulateJsonMethod = (simulateJsonMethod?.MakeGenericMethod(payloadType))
            ?? throw new InvalidOperationException("Failed to create a generic method for SimulateJsonEventAsync.");

        await (Task)genericSimulateJsonMethod.Invoke(null, [lambda, payload])!;
    }

    private static async Task SimulateJsonEventAsync<TPayload>(JsonLambda<TPayload> lambda, string payload)
        where TPayload : LambdaPayloadBase
    {
        Console.WriteLine("Simulating JsonLambda Event...");
        if (string.IsNullOrEmpty(payload))
        {
            throw new InvalidOperationException("Payload cannot be null or empty.");
        }

        var lambdaEvent = JsonSerializer.Deserialize<JsonElement>(payload);
        if (lambdaEvent.ValueKind == JsonValueKind.Undefined)
        {
            throw new InvalidOperationException("Failed to parse payload as JsonElement.");
        }

        await lambda.HandleJsonLambdaEventAsync(lambdaEvent);
    }
}
