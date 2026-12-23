namespace MooVC.Serialization.SynchronousClonerTests;

using static MooVC.Serialization.SynchronousCloner_Resources;

public sealed class WhenCloneIsCalled
{
    [Test]
    public async Task GivenACancelledTokenThenCancellationIsPropagated()
    {
        // Arrange
        Func<object, object> clone = Substitute.For<Func<object, object>>();
        var cloner = new TestableSynchronousCloner(clone);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => cloner.Clone(this, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = clone.DidNotReceive().Invoke(Arg.Any<object>());
    }

    [Test]
    public async Task GivenANullOriginalThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var cloner = new TestableSynchronousCloner(input => input);
        string? original = default;

        // Act
        Func<Task> act = () => cloner.Clone(original!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(original), CloneAsyncOriginalRequired);
    }

    [Test]
    public async Task GivenAnInstanceThenInstanceCloningIsRequested()
    {
        // Arrange
        bool wasInvoked = false;
        string instance = "Something something dark side...";

        object Cloner(object input)
        {
            wasInvoked = true;
            return input;
        }

        var cloner = new TestableSynchronousCloner(Cloner);

        // Act
        string clone = await cloner.Clone(instance, CancellationToken.None);

        // Assert
        _ = await Assert.That(wasInvoked).IsTrue();
        _ = await Assert.That(clone).IsEqualTo(instance);
    }
}