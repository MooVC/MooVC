namespace MooVC.Serialization.SynchronousSerializerTests;

using System.IO;

public sealed class WhenPerformSerializeIsCalled
{
    [Test]
    public async Task GivenACancelledTokenThenSynchronousWorkDoesNotStart()
    {
        // Arrange
        Action<object, Stream> callback = Substitute.For<Action<object, Stream>>();
        var serializer = new TestableSynchronousSerializer(onSerialize: callback);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => serializer.InvokePerformSerialize(string.Empty, Stream.Null, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        callback.DidNotReceive().Invoke(Arg.Any<object>(), Arg.Any<Stream>());
    }
}