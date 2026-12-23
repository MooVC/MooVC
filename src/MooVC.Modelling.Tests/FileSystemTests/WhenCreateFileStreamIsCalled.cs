namespace MooVC.Modelling.FileSystemTests;

using System.Text;
using Light.GuardClauses.Exceptions;
using static MooVC.Modelling.FileSystem_Resources;
using FileObject = System.IO.File;

public sealed class WhenCreateFileStreamIsCalled
{
    private const int BufferSize = 4096;
    private const string Content = "content";

    [Test]
    public async Task GivenANullPathThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var fileSystem = new FileSystem();
        string? path = default;

        // Act
        Action act = () => fileSystem.CreateFileStream(path!, BufferSize);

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
        Action act = () => fileSystem.CreateFileStream(path, BufferSize);

        // Assert
        await GuardAssert.Throws<EmptyStringException>(act, nameof(path), FileSystemPathEmpty);
    }

    [Test]
    public async Task GivenANegativeBufferSizeThenArgumentOutOfRangeExceptionIsThrown()
    {
        // Arrange
        const int bufferSize = -1;
        var fileSystem = new FileSystem();
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

        // Act
        Action act = () => fileSystem.CreateFileStream(path, bufferSize);

        // Assert
        await GuardAssert.Throws<ArgumentOutOfRangeException>(act, nameof(bufferSize), FileBufferSizeInvalid);
        _ = await Assert.That(FileObject.Exists(path)).IsFalse();
    }

    [Test]
    public async Task GivenFilePathThenWritableFileStreamIsReturned()
    {
        // Arrange
        IFileSystem fileSystem = new FileSystem();
        string filePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        byte[] bytes = Encoding.UTF8.GetBytes(Content);

        try
        {
            // Act
            await using (Stream stream = fileSystem.CreateFileStream(filePath, BufferSize))
            {
                await stream.WriteAsync(bytes, CancellationToken.None);
            }

            string value = await FileObject.ReadAllTextAsync(filePath);

            // Assert
            _ = await Assert.That(value).IsEqualTo(Content);
        }
        finally
        {
            if (FileObject.Exists(filePath))
            {
                FileObject.Delete(filePath);
            }
        }
    }
}