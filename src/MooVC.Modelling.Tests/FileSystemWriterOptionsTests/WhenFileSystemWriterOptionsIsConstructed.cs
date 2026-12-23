namespace MooVC.Modelling.FileSystemWriterOptionsTests;

using static MooVC.Modelling.FileSystemWriter_Resources;

public sealed class WhenFileSystemWriterOptionsIsConstructed
{
    [Test]
    [Arguments(-1)]
    public async Task GivenANegativeBufferSizeThenArgumentOutOfRangeExceptionIsThrown(int bufferSize)
    {
        // Act
        Action act = () => _ = new FileSystemWriter.Options(bufferSize);

        // Assert
        await GuardAssert.Throws<ArgumentOutOfRangeException>(act, nameof(bufferSize), FileBufferSizeInvalid);
    }

    [Test]
    public async Task GivenAZeroBufferSizeThenZeroIsPreserved()
    {
        // Act
        var options = new FileSystemWriter.Options(0);

        // Assert
        _ = await Assert.That(options.BufferSize).IsEqualTo(0);
    }

    [Test]
    public async Task GivenDefaultConstructorThenDefaultValuesAreApplied()
    {
        // Arrange
        // Act
        FileSystemWriter.Options options = new();

        // Assert
        _ = await Assert.That(options.BufferSize).IsEqualTo(FileSystemWriter.Options.Default.BufferSize);
    }
}