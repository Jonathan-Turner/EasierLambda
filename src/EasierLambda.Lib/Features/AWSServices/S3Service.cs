using Amazon.S3;
using Amazon.S3.Model;
using EasierLambda.Lib.Features.FileSystem;

namespace EasierLambda.Lib.Features.AWSServices;

public class S3Service(IAmazonS3 _s3Client) : IS3Service
{
    public async Task<string> GetFileContentsAsync(string bucketName, string objectKey)
    {
        var response = await _s3Client.GetObjectAsync(bucketName, objectKey);
        using var streamReader = new StreamReader(response.ResponseStream);

        return await streamReader.ReadToEndAsync();
    }

    public async Task UploadFileAsync(string bucketName, string objectKey, byte[] fileBytes)
    {
        using var memoryStream = new MemoryStream(fileBytes);
        var request = new PutObjectRequest
        {
            BucketName = bucketName,
            Key = objectKey,
            InputStream = memoryStream
        };

        var response = await _s3Client.PutObjectAsync(request);

        if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
        {
            throw new InvalidOperationException($"Failed to upload file to S3. Bucket: {bucketName}, Key: {objectKey}");
        }
    }

    public async Task MoveFileAsync(string bucketName, string sourceKey, string destinationKey)
    {
        var copyRequest = new CopyObjectRequest
        {
            SourceBucket = bucketName,
            SourceKey = sourceKey,
            DestinationBucket = bucketName,
            DestinationKey = destinationKey
        };
        var copyResponse = await _s3Client.CopyObjectAsync(copyRequest);

        if (copyResponse.HttpStatusCode != System.Net.HttpStatusCode.OK)
        {
            throw new InvalidOperationException($"Failed to copy file in S3. Bucket: {bucketName}, SourceKey: {sourceKey}, DestinationKey: {destinationKey}");
        }

        var deleteResponse = await _s3Client.DeleteObjectAsync(bucketName, sourceKey);

        if (deleteResponse.HttpStatusCode != System.Net.HttpStatusCode.NoContent &&
            deleteResponse.HttpStatusCode != System.Net.HttpStatusCode.OK)
        {
            throw new InvalidOperationException($"Failed to delete original file in S3 after copy. Bucket: {bucketName}, Key: {sourceKey}");
        }
    }

    public async Task ArchiveFileAsync(string bucketName, string objectKey, string archiveDirectory)
    {
        var fileName = Path.GetFileName(objectKey);
        var archivedFileName = FileSystemHelper.GetTimestampedFileName(fileName);
        var destinationKey = $"{archiveDirectory.TrimEnd('/')}/{archivedFileName}";

        await MoveFileAsync(bucketName, objectKey, destinationKey);
    }

    public async Task<byte[]> GetFileBytesAsync(string bucketName, string objectKey)
    {
        var response = await _s3Client.GetObjectAsync(bucketName, objectKey);
        using var ms = new MemoryStream();
        await response.ResponseStream.CopyToAsync(ms);

        return ms.ToArray();
    }

    public async Task DeleteFileAsync(string bucketName, string objectKey)
    {
        var response = await _s3Client.DeleteObjectAsync(bucketName, objectKey);

        if (response.HttpStatusCode != System.Net.HttpStatusCode.NoContent &&
            response.HttpStatusCode != System.Net.HttpStatusCode.OK)
        {
            throw new InvalidOperationException($"Failed to delete file from S3. Bucket: {bucketName}, Key: {objectKey}");
        }
    }
}
