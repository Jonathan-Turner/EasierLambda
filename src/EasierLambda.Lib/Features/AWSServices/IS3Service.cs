namespace EasierLambda.Lib.Features.AWSServices;

public interface IS3Service
{
    Task<string> GetFileContentsAsync(string bucketName, string objectKey);

    Task UploadFileAsync(string bucketName, string objectKey, byte[] fileBytes);

    Task MoveFileAsync(string bucketName, string sourceKey, string destinationKey);

    Task ArchiveFileAsync(string bucketName, string objectKey, string archiveDirectory);

    Task<byte[]> GetFileBytesAsync(string bucketName, string objectKey);

    Task DeleteFileAsync(string bucketName, string objectKey);
}
