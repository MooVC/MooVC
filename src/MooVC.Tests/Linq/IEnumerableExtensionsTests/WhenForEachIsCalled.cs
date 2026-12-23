namespace MooVC.Linq.IEnumerableExtensionsTests;

using static MooVC.Linq.IEnumerableExtensions_Resources;

public sealed class WhenForEachIsCalled
{
    [Test]
    public async Task GivenAnEnumerationWhenAnActionIsProvidedThenTheActionIsInvokedInOrderForEachEnumerationMember()
    {
        // Arrange
        int[] enumeration = [1, 2, 3];
        var invocations = new List<int>();

        void Action(int value)
        {
            invocations.Add(value);
        }

        // Act
        enumeration.ForEach(Action);

        // Assert
        _ = await Assert.That(invocations).IsEquivalentTo(enumeration);
    }

    [Test]
    public async Task GivenAnEnumerationWhenNoActionIsProvidedThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        int[] enumeration = [1, 2, 3];
        Action<int>? action = default;

        // Act
        Action act = () => enumeration.ForEach(action!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(action), ForActionRequired);
    }

    [Test]
    public async Task GivenANullEnumerationWhenAnActionIsProvidedThenTheActionIsGracefullyIgnored()
    {
        // Arrange
        IEnumerable<int>? enumeration = default;
        bool wasInvoked = false;

        void Action(int value)
        {
            wasInvoked = true;
        }

        // Act
        enumeration.ForEach(Action);

        // Assert
        _ = await Assert.That(wasInvoked).IsFalse();
    }

    [Test]
    public async Task GivenANullEnumerationWhenNoActionIsProvidedThenNoArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<int>? enumeration = default;

        // Act
        Action act = () => enumeration.ForEach(default!);

        // Assert
        _ = await Assert.That(act).ThrowsNothing();
    }
}