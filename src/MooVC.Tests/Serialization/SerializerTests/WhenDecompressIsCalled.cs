namespace MooVC.Serialization.SerializerTests;

using System.IO;
using MooVC.Compression;
using MooVC.Serialization.SynchronousSerializerTests;

public sealed class WhenDecompressIsCalled
{
    [Test]
    public async Task GivenACancelledTokenThenTheCompressorIsNotInvoked()
    {
        // Arrange
        ICompressor compressor = Substitute.For<ICompressor>();
        var serializer = new TestableSynchronousSerializer(compressor: compressor);
        using var source = new MemoryStream([1]);
        using var target = new MemoryStream();
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => serializer.InvokeDecompress(source, target, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = await compressor.DidNotReceive().Decompress(Arg.Any<Stream>(), Arg.Any<CancellationToken>());
        _ = await Assert.That(target.Length).IsEqualTo(0L);
    }
}