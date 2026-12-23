#if NET6_0_OR_GREATER
namespace MooVC.Serialization.Json.SerializerTests;

using System.Text.Json;
using MooVC.Compression;
using static MooVC.Serialization.Json.Serializer_Resources;
using Serializer = MooVC.Serialization.Json.Serializer;

public sealed class WhenDeserializeIsCalled
{
    [Test]
    public async Task GivenAJsonNullLiteralThenAJsonExceptionIsThrown()
    {
        // Arrange
        var serializer = new Serializer();
        byte[] data = "null"u8.ToArray();

        // Act
        Func<Task> act = () => serializer.Deserialize<TestClass>(data, CancellationToken.None);

        // Assert
        JsonException exception = await Assert.That(act).ThrowsExactly<JsonException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(PerformDeserializeFailed.Format(typeof(TestClass)));
    }

    [Test]
    public async Task GivenACancelledTokenThenTheByteSequenceIsNotEnumerated()
    {
        // Arrange
        var serializer = new Serializer();
        IEnumerable<byte> sequence = Substitute.For<IEnumerable<byte>>();
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act
        Func<Task> act = () => serializer.Deserialize<TestClass>(sequence, cancellationTokenSource.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellationTokenSource.Token);
        _ = sequence.DidNotReceive().GetEnumerator();
    }

    [Test]
    public async Task GivenACancelledTokenThenTheStreamIsNotDecompressed()
    {
        // Arrange
        ICompressor compressor = Substitute.For<ICompressor>();
        var serializer = new Serializer(compressor, options: default);
        using var stream = new MemoryStream([1, 2, 3, 4]);
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act
        Func<Task> act = () => serializer.Deserialize<TestClass>(stream, cancellationTokenSource.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellationTokenSource.Token);
        _ = await compressor.DidNotReceive().Decompress(Arg.Any<Stream>(), Arg.Any<CancellationToken>());
        _ = await Assert.That(stream.Position).IsEqualTo(0L);
    }

    [Test]
    public async Task GivenAValidSequenceThenAnInstanceIsReturned()
    {
        // Arrange
        var serializer = new Serializer();
        var instance = new TestClass { Property = "Test" };
        CancellationToken cancellationToken = CancellationToken.None;
        IEnumerable<byte> sequence = await serializer.Serialize(instance, cancellationToken);

        // Act
        TestClass result = await serializer.Deserialize<TestClass>(sequence, cancellationToken);

        // Assert
        _ = await Assert.That(result).IsNotNull();
        _ = await Assert.That(result.Property).IsEqualTo(instance.Property);
    }

    [Test]
    public async Task GivenAValidStreamThenAnInstanceIsReturnedAsync()
    {
        // Arrange
        var serializer = new Serializer();
        var instance = new TestClass { Property = "Test" };
        using var stream = new MemoryStream();
        CancellationToken cancellationToken = CancellationToken.None;
        await serializer.Serialize(instance, stream, cancellationToken);
        stream.Position = 0;

        // Act
        TestClass result = await serializer.Deserialize<TestClass>(stream, cancellationToken);

        // Assert
        _ = await Assert.That(result).IsNotNull();
        _ = await Assert.That(result.Property).IsEqualTo(instance.Property);
    }
}
#endif