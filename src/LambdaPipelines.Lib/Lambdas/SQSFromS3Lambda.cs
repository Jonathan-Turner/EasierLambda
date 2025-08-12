using Amazon.Lambda.S3Events;
using Amazon.Lambda.SQSEvents;
using Microsoft.Extensions.Logging;
using OMSIntegration.Lib.Payloads;
using OMSIntegration.Lib.S3;
using System.Text.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace OMSIntegration.Lib.Lambdas;

public abstract class SQSFromS3Lambda<TPayload> : SQSLambda<TPayload>
    where TPayload : LambdaPayloadBase
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected string EventBucketName = null!;
    protected string EventObjectKey = null!;

    protected abstract string? EventFileArchiveFolder { get; }

    private IS3Service? _s3Service;
    public virtual IS3Service S3Service
    {
        get => _s3Service ??= ResolveService<IS3Service>();
        set => _s3Service = value;
    }

    public override LambdaType LambdaType => LambdaType.SQSFromS3;

    protected virtual TPayload MapFileContentsToPayload(string fileContents, string fileName)
    {
        return JsonSerializer.Deserialize<TPayload>(fileContents)
            ?? throw new InvalidOperationException($"Failed to deserialize file contents into {typeof(TPayload).Name}");
    }

    private async Task<TPayload> FetchAndMapS3FileToPayloadAsync(string bucketName, string objectKey)
    {
        EventBucketName = bucketName;
        EventObjectKey = objectKey;

        Logger.LogDebug("Fetching file from S3 bucket {BucketName} with key {ObjectKey} for xrayTraceId: {XrayTraceId}", bucketName, objectKey, XrayTraceId);

        var fileContents = await S3Service.GetFileContentsAsync(bucketName, objectKey);

        return MapFileContentsToPayload(fileContents, objectKey);
    }

    public override async Task<IEnumerable<TPayload>> GetEventPayloadsAsync(SQSMessage message)
    {
        var s3Event = JsonSerializer.Deserialize<S3Event>(message.Body, _jsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize SQS message body into S3Event: {message.Body}");

        var payloads = new List<TPayload>();
        foreach (var s3Record in s3Event.Records)
        {
            var payload = await FetchAndMapS3FileToPayloadAsync(s3Record.S3.Bucket.Name, s3Record.S3.Object.Key);
            payloads.Add(payload);
        }

        return payloads;
    }

    public override async Task PostLambdaCleanupAsync()
    {
        // TODO: We could also implement a straight delete option if we wanted, driven by config. Leaving it with an archive for now.
        if (!string.IsNullOrEmpty(EventBucketName)
            && !string.IsNullOrEmpty(EventObjectKey)
            && !string.IsNullOrEmpty(EventFileArchiveFolder)
            && _s3Service != null)
        {
            Logger.LogInformation("Cleaning up file in S3 bucket {BucketName} with key {ObjectKey} into archive folder {ArchiveFolder} for xrayTraceId: {XrayTraceId}"
                , EventBucketName, EventObjectKey, EventFileArchiveFolder, XrayTraceId);

            await _s3Service.ArchiveFileAsync(EventBucketName, EventObjectKey, EventFileArchiveFolder);
        }
        else
        {
            Logger.LogInformation("File cleanup for bucket {BucketName} with key {ObjectKey} skipped due to missing archive configuration for xrayTraceId: {XrayTraceId}"
                , EventBucketName, EventObjectKey, XrayTraceId);
        }
    }
}
