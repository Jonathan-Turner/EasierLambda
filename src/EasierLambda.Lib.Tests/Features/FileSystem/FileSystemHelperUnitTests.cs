using System.Text.RegularExpressions;
using EasierLambda.Lib.Features.FileSystem;

namespace EasierLambda.Lib.Tests.Features.FileSystem;

public class FileSystemHelperUnitTests
{
    [Theory]
    [InlineData("file.txt", @"^file_\d{14}\.txt$")]
    [InlineData("archive.tar.gz", @"^archive\.tar_\d{14}\.gz$")]
    [InlineData("noext", @"^noext_\d{14}$")]
    [InlineData("my.file.name.csv", @"^my\.file\.name_\d{14}\.csv$")]
    public void GetTimestampedFileName_AppendsTimestampCorrectly(string input, string expectedPattern)
    {
        var result = FileSystemHelper.GetTimestampedFileName(input);

        // Should match the expected pattern (timestamp in format yyyyMMddHHmmss)
        Regex.IsMatch(result, expectedPattern).ShouldBeTrue();
    }
}
