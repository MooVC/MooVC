namespace MooVC.Serialization.ClonerTests;

using static MooVC.Serialization.Cloner_Resources;

public sealed class WhenCloneIsCalled
{
    [Test]
    public async Task GivenACancelledTokenThenCancellationIsPropagated()
    {
        // Arrange
        ISerializer serializer = Substitute.For<ISerializer>();
        var cloner = new Cloner(serializer);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => cloner.Clone(this, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = await serializer.DidNotReceive().Serialize(this, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenCancellationDuringSerializationThenDeserializationDoesNotStart()
    {
        // Arrange
        ISerializer serializer = Substitute.For<ISerializer>();
        var cloner = new Cloner(serializer);
        using var cancellation = new CancellationTokenSource();

        var serialized = new TaskCompletionSource<IEnumerable<byte>>(TaskCreationOptions.RunContinuationsAsynchronously);
        _ = serializer.Serialize(this, cancellation.Token).Returns(serialized.Task);

        // Act
        Task<WhenCloneIsCalled> clone = cloner.Clone(this, cancellation.Token);
        await cancellation.CancelAsync();
        serialized.SetResult([]);
        Func<Task> act = () => clone;

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = await serializer.DidNotReceive().Deserialize<WhenCloneIsCalled>(Arg.Any<IEnumerable<byte>>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task GivenAnInstanceThenTheSerializerIsInvoked()
    {
        // Arrange
        WhenCloneIsCalled instance = this;
        ISerializer serializer = Substitute.For<ISerializer>();
        var cloner = new Cloner(serializer);
        IEnumerable<byte> binary = [1, 2, 3];

        _ = serializer
            .Serialize(instance, Arg.Any<CancellationToken>())
            .Returns(binary);

        _ = serializer
            .Deserialize<WhenCloneIsCalled>(binary, Arg.Any<CancellationToken>())
            .Returns(this);

        // Act
        WhenCloneIsCalled clone = await cloner.Clone(instance, CancellationToken.None);

        // Assert
        _ = await serializer.Received(1).Serialize(instance, Arg.Any<CancellationToken>());
        _ = await serializer.Received(1).Deserialize<WhenCloneIsCalled>(binary, Arg.Any<CancellationToken>());

        _ = await Assert.That(clone).IsEqualTo(instance);
    }

    [Test]
    public async Task GivenNullInstanceThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        WhenCloneIsCalled original = default!;
        ISerializer serializer = Substitute.For<ISerializer>();
        var cloner = new Cloner(serializer);

        // Act
        Func<Task> act = async () => await cloner.Clone(original, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(original), CloneAsyncOriginalRequired);
    }
}