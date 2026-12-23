namespace MooVC.Modelling.FileSystemTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Modelling.FileSystem_Resources;

public sealed class WhenGetFullPathIsCalled
{
    [Test]
    public async Task GivenANullPathThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var fileSystem = new FileSystem();
        string? path = default;

        // Act
        Action act = () => fileSystem.GetFullPath(path!);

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
        Action act = () => fileSystem.GetFullPath(path);

        // Assert
        await GuardAssert.Throws<EmptyStringException>(act, nameof(path), FileSystemPathEmpty);
    }

    [Test]
    public async Task GivenRelativePathThenAbsolutePathIsReturned()
    {
        // Arrange
        IFileSystem fileSystem = new FileSystem();
        string relativePath = Path.Combine("root", "leaf");
        string expected = Path.GetFullPath(relativePath);

        // Act
        string fullPath = fileSystem.GetFullPath(relativePath);

        // Assert
        _ = await Assert.That(fullPath).IsEqualTo(expected);
    }
}