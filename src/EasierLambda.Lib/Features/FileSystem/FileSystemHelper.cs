namespace EasierLambda.Lib.Features.FileSystem;

public static class FileSystemHelper
{
    public static string GetTimestampedFileName(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

        return $"{fileNameWithoutExt}_{timestamp}{extension}";
    }
}
