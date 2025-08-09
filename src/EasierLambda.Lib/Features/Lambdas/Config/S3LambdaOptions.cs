namespace EasierLambda.Lib.Features.Lambdas.Config;

public class S3LambdaOptions
{
    public FileCleanupStrategy CleanupStrategy { get; }

    public string? ArchiveFolder { get; }

    public S3LambdaOptions(FileCleanupStrategy cleanupStrategy, string? archiveFolder = null)
    {
        CleanupStrategy = cleanupStrategy;
        ArchiveFolder = archiveFolder;

        if (CleanupStrategy == FileCleanupStrategy.Archive && string.IsNullOrWhiteSpace(ArchiveFolder))
        {
            throw new ArgumentException("ArchiveFolder must be provided when CleanupStrategy is Archive.", nameof(archiveFolder));
        }
    }
}

public enum FileCleanupStrategy
{
    None,
    Archive,
    Delete
}
