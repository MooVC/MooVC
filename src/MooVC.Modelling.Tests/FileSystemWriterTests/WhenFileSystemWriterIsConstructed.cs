namespace MooVC.Modelling.FileSystemWriterTests;

using Microsoft.Extensions.Options;
using static MooVC.Modelling.FileSystemWriter_Resources;

public sealed class WhenFileSystemWriterIsConstructed
{
    [Test]
    public async Task GivenANullFileSystemThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        IFileSystem? fileSystem = default;
        IOptionsSnapshot<FileSystemWriter.Options> options = Substitute.For<IOptionsSnapshot<FileSystemWriter.Options>>();

        // Act
        Action act = () => _ = new FileSystemWriter(fileSystem!, options);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(fileSystem), WriteFileSystemRequired);
    }

    [Test]
    public async Task GivenNullOptionsThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var fileSystem = new InMemoryFileSystem();
        IOptionsSnapshot<FileSystemWriter.Options>? options = default;

        // Act
        Action act = () => _ = new FileSystemWriter(fileSystem, options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), WriteOptionsRequired);
    }
}