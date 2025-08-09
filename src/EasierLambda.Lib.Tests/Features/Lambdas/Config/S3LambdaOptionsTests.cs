using EasierLambda.Lib.Features.Lambdas.Config;

namespace EasierLambda.Lib.Tests.Features.Lambdas.Config;

public class S3LambdaOptionsTests
{
    [Fact]
    public void Constructor_WithArchiveStrategyAndNullFolder_ThrowsArgumentException()
    {
        Should.Throw<ArgumentException>(() => new S3LambdaOptions(FileCleanupStrategy.Archive, null));
    }

    [Fact]
    public void Constructor_WithArchiveStrategyAndEmptyFolder_ThrowsArgumentException()
    {
        Should.Throw<ArgumentException>(() => new S3LambdaOptions(FileCleanupStrategy.Archive, string.Empty));
    }

    [Fact]
    public void Constructor_WithArchiveStrategy_AndValidProperties_DoesNotThrow()
    {
        Should.NotThrow(() => new S3LambdaOptions(FileCleanupStrategy.Archive, "archive-folder"));
    }
}
