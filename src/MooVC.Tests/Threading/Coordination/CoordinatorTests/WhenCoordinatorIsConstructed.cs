namespace MooVC.Threading.Coordination.CoordinatorTests;

using MooVC.Threading.Coordination;
using static MooVC.Threading.Coordination.Coordinator_Resources;

public sealed class WhenCoordinatorIsConstructed
{
    [Test]
    [Arguments(-2L)]
    [Arguments((long)int.MaxValue + 1)]
    public async Task GivenAnInvalidDefaultTimeoutThenAnArgumentOutOfRangeExceptionIsThrown(long milliseconds)
    {
        // Arrange
        TimeSpan @default = TimeSpan.FromMilliseconds(milliseconds);

        // Act
        Action act = () => new Coordinator<string>(@default).Dispose();

        // Assert
        await GuardAssert.Throws<ArgumentOutOfRangeException>(act, nameof(@default), CoordinationTimeoutInvalid);
    }

    [Test]
    [Arguments(Timeout.Infinite)]
    [Arguments(0)]
    [Arguments(int.MaxValue)]
    public async Task GivenAValidDefaultTimeoutThenTheCoordinatorCanBeUsed(int milliseconds)
    {
        // Arrange
        using var coordinator = new Coordinator<string>(TimeSpan.FromMilliseconds(milliseconds));

        // Act
        using IContext<string> context = await coordinator.Apply(string.Empty, CancellationToken.None);

        // Assert
        _ = await Assert.That(context.Subject).IsEqualTo(string.Empty);
    }
}