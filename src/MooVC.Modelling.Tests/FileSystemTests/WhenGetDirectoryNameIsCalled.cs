namespace MooVC.Modelling.FileSystemTests;

using static MooVC.Modelling.FileSystem_Resources;

public sealed class WhenGetDirectoryNameIsCalled
{
    [Test]
    public async Task GivenANullPathThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        IFileSystem fileSystem = new FileSystem();
        string? path = default;

        // Act
        Action act = () => fileSystem.GetDirectoryName(path!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(path), FileSystemPathRequired);
    }

    [Test]
    public async Task GivenFilePathThenDirectoryPathIsReturned()
    {
        // Arrange
        IFileSystem fileSystem = new FileSystem();
        string directoryPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string filePath = Path.Combine(directoryPath, "content.txt");

        // Act
        string? value = fileSystem.GetDirectoryName(filePath);

        // Assert
        _ = await Assert.That(value).IsEqualTo(directoryPath);
    }
}