#if NET6_0_OR_GREATER
namespace MooVC.Serialization.Json.SerializerTests;

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Serializer = MooVC.Serialization.Json.Serializer;

public sealed class WhenSerializeIsCalled
{
    [Test]
    public async Task GivenACancelledTokenThenByteSerializationDoesNotStart()
    {
        // Arrange
        IJsonTypeInfoResolver resolver = Substitute.For<IJsonTypeInfoResolver>();
        var serializer = new Serializer(new JsonSerializerOptions { TypeInfoResolver = resolver });
        var instance = new TestClass { Property = "Test" };
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act
        Func<Task> act = () => serializer.Serialize(instance, cancellationTokenSource.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellationTokenSource.Token);
        _ = resolver.DidNotReceive().GetTypeInfo(Arg.Any<Type>(), Arg.Any<JsonSerializerOptions>());
    }

    [Test]
    public async Task GivenACancelledTokenThenStreamSerializationDoesNotStart()
    {
        // Arrange
        IJsonTypeInfoResolver resolver = Substitute.For<IJsonTypeInfoResolver>();
        var serializer = new Serializer(new JsonSerializerOptions { TypeInfoResolver = resolver });
        var instance = new TestClass { Property = "Test" };
        using var stream = new MemoryStream();
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act
        Func<Task> act = () => serializer.Serialize(instance, stream, cancellationTokenSource.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellationTokenSource.Token);
        _ = resolver.DidNotReceive().GetTypeInfo(Arg.Any<Type>(), Arg.Any<JsonSerializerOptions>());
        _ = await Assert.That(stream.Length).IsEqualTo(0L);
    }

    [Test]
    public async Task GivenAnInstanceAndStreamThenTheStreamIsPopulatedAsync()
    {
        // Arrange
        var serializer = new Serializer();
        var instance = new TestClass { Property = "Test" };
        using var stream = new MemoryStream();
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        await serializer.Serialize(instance, stream, cancellationToken);

        // Assert
        _ = await Assert.That(stream.Length).IsGreaterThan(0);
    }

    [Test]
    public async Task GivenAnInstanceThenAValidSequenceIsReturned()
    {
        // Arrange
        var serializer = new Serializer();
        var instance = new TestClass { Property = "Test" };
        CancellationToken cancellationToken = CancellationToken.None;

        // Act
        IEnumerable<byte> result = await serializer.Serialize(instance, cancellationToken);

        // Assert
        _ = await Assert.That(result).IsNotEmpty();
    }
}
#endif