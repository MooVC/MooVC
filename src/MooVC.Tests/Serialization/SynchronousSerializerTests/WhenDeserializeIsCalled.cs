namespace MooVC.Serialization.SynchronousSerializerTests;

using System.IO;
using MooVC.Compression;
using static MooVC.Serialization.Serializer_Resources;

public sealed class WhenDeserializeIsCalled
{
    [Test]
    public async Task GivenNullDataThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var serializer = new TestableSynchronousSerializer();
        IEnumerable<byte>? data = default;

        // Act
        Func<Task> act = () => serializer.Deserialize<string>(data!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(data), DeserializeAsyncDataRequired);
    }

    [Test]
    public async Task GivenANullSourceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var serializer = new TestableSynchronousSerializer();
        Stream? source = default;

        // Act
        Func<Task> act = () => serializer.Deserialize<string>(source!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(source), DeserializeAsyncSourceRequired);
    }

    [Test]
    public async Task GivenAnUnreadableSourceThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var serializer = new TestableSynchronousSerializer();
        using Stream source = Substitute.For<Stream>();

        // Act
        Func<Task> act = () => serializer.Deserialize<string>(source, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(source), ReadSourceRequired);
    }

    [Test]
    public async Task GivenACompressorThenCompressAsyncIsInvoked()
    {
        // Arrange
        ICompressor compressor = Substitute.For<ICompressor>();

        _ = compressor
            .Decompress(Arg.Any<Stream>(), Arg.Any<CancellationToken>())
            .Returns(info => info.Arg<Stream>());

        var serializer = new TestableSynchronousSerializer(
            compressor: compressor,
            onDeserialize: instance => "Something irrelevant");

        using var source = new MemoryStream();

        // Act
        _ = await serializer.Deserialize<string>(source, CancellationToken.None);

        // Assert
        _ = await compressor.Received(1).Decompress(Arg.Any<Stream>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAStreamThenStreamDeserializationIsRequested()
    {
        // Arrange
        byte[] expected = [1, 2, 3];
        string instance = "Something something dark side...";
        bool wasInvoked = false;

        object Deserializer(object input)
        {
            wasInvoked = true;
            return instance;
        }

        var serializer = new TestableSynchronousSerializer(onDeserialize: Deserializer);
        using var stream = new MemoryStream(expected);

        // Act
        string deserialized = await serializer.Deserialize<string>(stream, CancellationToken.None);

        // Assert
        _ = await Assert.That(wasInvoked).IsTrue();
        _ = await Assert.That(deserialized).IsEqualTo(instance);
    }

    [Test]
    public async Task GivenDataThenDataDeserializationIsRequested()
    {
        // Arrange
        byte[] expected = [1, 2, 3];
        string instance = "Something something dark side...";
        bool wasInvoked = false;

        object Deserializer(object input)
        {
            wasInvoked = true;
            return instance;
        }

        var serializer = new TestableSynchronousSerializer(onDeserialize: Deserializer);

        // Act
        string deserialized = await serializer.Deserialize<string>(expected, CancellationToken.None);

        // Assert
        _ = await Assert.That(wasInvoked).IsTrue();
        _ = await Assert.That(deserialized).IsEqualTo(instance);
    }
}