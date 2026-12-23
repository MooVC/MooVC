namespace MooVC.Compression.StreamCompressorTests;

using System.IO;
using System.IO.Compression;
using System.Text;
using static MooVC.Compression.Compressor_Resources;
using static MooVC.Compression.StreamCompressor_Resources;

public sealed class WhenDecompressIsCalled
{
    [Test]
    public async Task GivenBytesAndACancelledTokenThenDataIsNotEnumerated()
    {
        // Arrange
        var compressor = new TestableStreamCompressor(new StreamCompressor.Options());
        IEnumerable<byte> data = Substitute.For<IEnumerable<byte>>();
        using var cancellation = new CancellationTokenSource();

        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => compressor.Decompress(data, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = data.DidNotReceive().GetEnumerator();
    }

    [Test]
    public async Task GivenAnUnreadableStreamThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var compressor = new TestableStreamCompressor(new StreamCompressor.Options());
        using Stream source = Substitute.For<Stream>();

        // Act
        Func<Task> act = () => compressor.Decompress(source, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(source), ReadSourceRequired);
    }

    [Test]
    public async Task GivenNullDataThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compressor = new TestableStreamCompressor(new StreamCompressor.Options());
        IEnumerable<byte>? data = default;

        // Act
        Func<Task> act = () => compressor.Decompress(data!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(data), DecompressDataRequired);
    }

    [Test]
    public async Task GivenNullSourceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compressor = new TestableStreamCompressor(new StreamCompressor.Options());
        Stream? source = default;

        // Act
        Func<Task> act = () => compressor.Decompress(source!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(source), ReadSourceRequired);
    }

    [Test]
    public async Task GivenOptionsChangedAfterConstructionThenOriginalSettingsAreUsed()
    {
        // Arrange
        const int bufferSize = 1;
        const string payload = "Stream contents survive a round trip with a one byte buffer.";
        byte[] expected = Encoding.UTF8.GetBytes(payload);
        var options = new StreamCompressor.Options { BufferSize = bufferSize, Level = CompressionLevel.Fastest };
        var compressor = new TestableStreamCompressor(options);
        using var source = new MemoryStream(expected);
        using Stream compressed = await compressor.Compress(source, CancellationToken.None);
        compressed.Position = 0;
        options.BufferSize = 0;
        options.Level = CompressionLevel.NoCompression;

        // Act
        using Stream decompressed = await compressor.Decompress(compressed, CancellationToken.None);

        // Assert
        _ = await Assert.That(compressor.DecompressionLevel).IsEqualTo(CompressionLevel.Fastest);
        _ = await Assert.That(((MemoryStream)decompressed).ToArray().SequenceEqual(expected)).IsTrue();
        _ = await Assert.That(compressed.CanRead).IsTrue();
        _ = await Assert.That(decompressed.CanRead).IsTrue();
    }

    [Test]
    public async Task GivenACancelledTokenThenTheStreamFactoryIsNotCalled()
    {
        // Arrange
        var compressor = new TestableStreamCompressor();
        using var source = new MemoryStream();
        using var cancellation = new CancellationTokenSource();

        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => compressor.Decompress(source, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = await Assert.That(compressor.WasStreamFactoryCalled).IsFalse();
        _ = await Assert.That(source.CanRead).IsTrue();
    }
}