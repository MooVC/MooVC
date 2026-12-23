namespace MooVC.Compression.StreamCompressorTests;

using System.IO;
using System.IO.Compression;
using System.Text;
using static MooVC.Compression.Compressor_Resources;
using static MooVC.Compression.StreamCompressor_Resources;

public sealed class WhenCompressIsCalled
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
        Func<Task> act = () => compressor.Compress(data, cancellation.Token);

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
        Func<Task> act = () => compressor.Compress(source, CancellationToken.None);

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
        Func<Task> act = () => compressor.Compress(data!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(data), CompressDataRequired);
    }

    [Test]
    public async Task GivenNullSourceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var compressor = new TestableStreamCompressor(new StreamCompressor.Options());
        Stream? source = default;

        // Act
        Func<Task> act = () => compressor.Compress(source!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(source), ReadSourceRequired);
    }

    [Test]
    public async Task GivenOptionsChangedAfterConstructionThenOriginalSettingsAreUsed()
    {
        // Arrange
        const int bufferSize = 7;
        const string payload = "Compression settings are captured when the compressor is constructed.";
        var options = new StreamCompressor.Options { BufferSize = bufferSize, Level = CompressionLevel.Fastest };
        var compressor = new TestableStreamCompressor(options);
        using var source = new RecordingStream(Encoding.UTF8.GetBytes(payload));
        using var cancellation = new CancellationTokenSource();
        options.BufferSize = 0;
        options.Level = CompressionLevel.NoCompression;

        // Act
        using Stream compressed = await compressor.Compress(source, cancellation.Token);

        // Assert
        _ = await Assert.That(source.BufferSize).IsEqualTo(bufferSize);
        _ = await Assert.That(source.CancellationToken).IsEqualTo(cancellation.Token);
        _ = await Assert.That(compressor.CompressionLevel).IsEqualTo(CompressionLevel.Fastest);
        _ = await Assert.That(compressed.CanRead).IsTrue();
        _ = await Assert.That(source.CanRead).IsTrue();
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
        Func<Task> act = () => compressor.Compress(source, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = await Assert.That(compressor.WasStreamFactoryCalled).IsFalse();
        _ = await Assert.That(source.CanRead).IsTrue();
    }

    private sealed class RecordingStream(byte[] data)
        : MemoryStream(data)
    {
        public int BufferSize { get; private set; }

        public CancellationToken CancellationToken { get; private set; }

        public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken)
        {
            BufferSize = bufferSize;
            CancellationToken = cancellationToken;

            return base.CopyToAsync(destination, bufferSize, cancellationToken);
        }
    }
}