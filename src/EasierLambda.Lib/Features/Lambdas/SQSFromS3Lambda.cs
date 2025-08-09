using Amazon.Lambda.S3Events;
using EasierLambda.Lib.Features.AWSServices;
using EasierLambda.Lib.Features.Lambdas.Config;
using EasierLambda.Lib.Features.Payloads;
using EasierLambda.Lib.Features.Startup;
using Microsoft.Extensions.Logging;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EasierLambda.Lib.Features.Lambdas;

public abstract class SQSFromS3Lambda<TPayload> : SQSLambda<TPayload>
    where TPayload : LambdaPayloadBase
{
    public override LambdaType LambdaType => LambdaType.SQSFromS3;

    public S3LambdaOptions S3LambdaOptions { get; set; } = new S3LambdaOptions(FileCleanupStrategy.None);

    protected string EventBucketName = null!;
    protected string EventObjectKey = null!;

    [Inject]
    public required IS3Service S3Service { get; set; }

    protected virtual TPayload MapFileContentsToPayload(string fileContents, string fileName)
    {
        return JsonSerializer.Deserialize<TPayload>(fileContents)
            ?? throw new InvalidOperationException($"Failed to deserialize file contents into {typeof(TPayload).Name}");
    }

    public override async Task<IEnumerable<TPayload>> GetEventPayloadsAsync(SQSMessage message)
    {
        var s3Event = JsonSerializer.Deserialize<S3Event>(message.Body, JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize SQS message body into S3Event: {message.Body}");

        var payloads = new List<TPayload>();
        foreach (var s3Record in s3Event.Records)
        {
            var payload = await FetchAndMapS3FileToPayloadAsync(s3Record.S3.Bucket.Name, s3Record.S3.Object.Key);
            payloads.Add(payload);
        }

        return payloads;
    }

    private async Task<TPayload> FetchAndMapS3FileToPayloadAsync(string bucketName, string objectKey)
    {
        EventBucketName = bucketName;
        EventObjectKey = objectKey;

        Logger.LogDebug("Fetching file from S3 bucket {BucketName} with key {ObjectKey} for xrayTraceId: {XrayTraceId}", bucketName, objectKey, XrayTraceId);
        var fileContents = await S3Service.GetFileContentsAsync(bucketName, objectKey);

        return MapFileContentsToPayload(fileContents, objectKey);
    }

    public override async Task PostLambdaCleanupAsync()
    {
        switch(S3LambdaOptions.CleanupStrategy)
        {
            case FileCleanupStrategy.Archive:
                await S3Service.ArchiveFileAsync(EventBucketName, EventObjectKey, S3LambdaOptions.ArchiveFolder!);

                break;
            case FileCleanupStrategy.Delete:
                await S3Service.DeleteFileAsync(EventBucketName, EventObjectKey);

                break;
            case FileCleanupStrategy.None:
                Logger.LogInformation("File cleanup for bucket {BucketName} with key {ObjectKey} skipped due to FileCleanupStrategy.None for xrayTraceId: {XrayTraceId}"
                    , EventBucketName, EventObjectKey, XrayTraceId);

                break;
            default:
                throw new InvalidOperationException($"Unsupported file cleanup strategy: {S3LambdaOptions.CleanupStrategy}");
        }
    }
}
