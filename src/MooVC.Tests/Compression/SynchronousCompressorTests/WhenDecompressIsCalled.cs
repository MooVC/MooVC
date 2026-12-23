namespace MooVC.Compression.SynchronousCompressorTests;

using System.IO;
using static MooVC.Compression.SynchronousCompressor_Resources;

public sealed class WhenDecompressIsCalled
{
    [Test]
    public async Task GivenANullSourceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compressor = new TestableSynchronousCompressor();
        Stream? source = default;

        // Act
        Func<Task> act = () => compressor.Decompress(source!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(source), ReadSourceRequired);
    }

    [Test]
    public async Task GivenACancelledTokenThenProcessingDoesNotStart()
    {
        // Arrange
        var compressor = new TestableSynchronousCompressor();
        using var cancellation = new CancellationTokenSource();

        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => compressor.Decompress(Stream.Null, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = await Assert.That(compressor.WasProcessingStarted).IsFalse();
    }

    [Test]
    public async Task GivenAnUnreadableStreamThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var compressor = new TestableSynchronousCompressor();
        using Stream source = Substitute.For<Stream>();

        // Act
        Func<Task> act = () => compressor.Decompress(source, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(source), ReadSourceRequired);
    }
}