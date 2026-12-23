namespace MooVC.Modelling.FileSystemTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Modelling.FileSystem_Resources;

public sealed class WhenCreateDirectoryIsCalled
{
    [Test]
    public async Task GivenANullPathThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var fileSystem = new FileSystem();
        string? path = default;

        // Act
        Action act = () => fileSystem.CreateDirectory(path!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(path), FileSystemPathEmpty);
    }

    [Test]
    public async Task GivenAnEmptyPathThenEmptyStringExceptionIsThrown()
    {
        // Arrange
        var fileSystem = new FileSystem();
        string path = string.Empty;

        // Act
        Action act = () => fileSystem.CreateDirectory(path);

        // Assert
        await GuardAssert.Throws<EmptyStringException>(act, nameof(path), FileSystemPathEmpty);
    }

    [Test]
    public async Task GivenPathThenDirectoryIsCreated()
    {
        // Arrange
        IFileSystem fileSystem = new FileSystem();
        string directoryPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        try
        {
            // Act
            fileSystem.CreateDirectory(directoryPath);

            // Assert
            _ = await Assert.That(Directory.Exists(directoryPath)).IsTrue();
        }
        finally
        {
            if (Directory.Exists(directoryPath))
            {
                Directory.Delete(directoryPath, recursive: true);
            }
        }
    }
}