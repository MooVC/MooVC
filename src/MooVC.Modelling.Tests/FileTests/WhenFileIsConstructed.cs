namespace MooVC.Modelling.FileTests;

using static MooVC.Modelling.File_Resources;
using static MooVC.Modelling.FileTests.FileTestsData;

public sealed class WhenFileIsConstructed
{
    [Test]
    [Arguments(null, DefaultExtension, DefaultName, DefaultPath, nameof(content))]
    [Arguments(DefaultContent, null, DefaultName, DefaultPath, nameof(extension))]
    [Arguments(DefaultContent, DefaultExtension, null, DefaultPath, nameof(name))]
    [Arguments(DefaultContent, DefaultExtension, DefaultName, null, nameof(path))]
    public async Task GivenANullArgumentThenArgumentNullExceptionNamesTheParameter(
        string? content,
        string? extension,
        string? name,
        string? path,
        string parameterName)
    {
        // Arrange
        string expectedMessage = parameterName switch
        {
            nameof(content) => FileContentRequired,
            nameof(extension) => FileExtensionRequired,
            nameof(name) => FileNameRequired,
            nameof(path) => FilePathRequired,
            _ => throw new ArgumentOutOfRangeException(nameof(parameterName)),
        };

        // Act
        Action act = () => _ = new File(content!, extension!, name!, path!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, parameterName, expectedMessage);
    }

    [Test]
    public async Task GivenAnEmptyDotfileAtTheRootThenItsNameIsPreserved()
    {
        // Arrange
        const string Extension = "gitignore";
        const string Expected = ".gitignore";

        // Act
        var file = new File(string.Empty, Extension, string.Empty, string.Empty);

        // Assert
        _ = await Assert.That(file.FullPath).IsEqualTo(Expected);
    }
}