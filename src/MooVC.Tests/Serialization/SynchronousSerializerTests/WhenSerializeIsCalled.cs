namespace MooVC.Serialization.SynchronousSerializerTests;

using System.IO;
using MooVC.Compression;
using static MooVC.Serialization.Serializer_Resources;

public sealed class WhenSerializeIsCalled
{
    [Test]
    public async Task GivenAReadOnlyTargetThenAnArgumentExceptionIsThrown()
    {
        // Arrange
        var serializer = new TestableSynchronousSerializer();
        using var target = new MemoryStream([], writable: false);

        // Act
        Func<Task> act = () => serializer.Serialize(string.Empty, target, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(target), WriteTargetRequired);
    }

    [Test]
    public async Task GivenACompressorThenCompressAsyncIsInvoked()
    {
        // Arrange
        string instance = "Something something dark side...";
        ICompressor compressor = Substitute.For<ICompressor>();

        _ = compressor
            .Compress(Arg.Any<Stream>(), Arg.Any<CancellationToken>())
            .Returns(info => info.Arg<Stream>());

        var serializer = new TestableSynchronousSerializer(
            compressor: compressor,
            onSerialize: (_, _) => { });

        // Act
        _ = await serializer.Serialize(instance, CancellationToken.None);

        // Assert
        _ = await compressor.Received().Compress(Arg.Any<Stream>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAnInstanceThenDataSerializationIsRequested()
    {
        // Arrange
        using var stream = new MemoryStream();
        string instance = "Something something dark side...";
        bool wasInvoked = false;

        void Serializer(object input1, object input2)
        {
            wasInvoked = true;
        }

        var serializer = new TestableSynchronousSerializer(onSerialize: Serializer);

        // Act
        _ = await serializer.Serialize(instance, CancellationToken.None);

        // Assert
        _ = await Assert.That(wasInvoked).IsTrue();
    }

    [Test]
    public async Task GivenAStreamThenStreamSerializationIsRequested()
    {
        // Arrange
        using var stream = new MemoryStream();
        string instance = "Something something dark side...";
        bool wasInvoked = false;

        void Serializer(object input1, object input2)
        {
            wasInvoked = true;
        }

        var serializer = new TestableSynchronousSerializer(onSerialize: Serializer);

        // Act
        await serializer.Serialize(instance, stream, CancellationToken.None);

        // Assert
        _ = await Assert.That(wasInvoked).IsTrue();
    }

    [Test]
    public async Task GivenNullInstanceThenDataSerializationIsRequested()
    {
        // Arrange
        using var stream = new MemoryStream();
        string? instance = default;
        bool wasInvoked = false;

        void Serializer(object input1, object input2)
        {
            wasInvoked = true;
        }

        var serializer = new TestableSynchronousSerializer(onSerialize: Serializer);

        // Act
        _ = await serializer.Serialize(instance!, CancellationToken.None);

        // Assert
        _ = await Assert.That(wasInvoked).IsTrue();
    }

    [Test]
    public async Task GivenNullStreamThenThrowsArgumentNullException()
    {
        // Arrange
        string instance = "Something something dark side...";
        var serializer = new TestableSynchronousSerializer(onSerialize: (_, _) => { });
        Stream? target = default;

        // Act
        Func<Task> act = async () => await serializer.Serialize(instance, target!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(target), SerializeAsyncTargetRequired);
    }
}