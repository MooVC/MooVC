namespace MooVC.Linq.IEnumerableExtensionsTests;

using static MooVC.Linq.IEnumerableExtensions_Resources;

public sealed class WhenForIsCalled
{
    [Test]
    public async Task GivenAnEnumerationThenTheCorrectIndexIsPassedToTheActionForEachEnumerationMember()
    {
        // Arrange
        int[] enumeration = [1, 2, 3];
        var indexes = new List<int>();

        void Action(int index, int value)
        {
            indexes.Add(index);
        }

        // Act
        enumeration.For(Action);

        // Assert
        _ = await Assert.That(indexes).IsEquivalentTo([0, 1, 2]);
    }

    [Test]
    public async Task GivenAnEnumerationWhenAnActionIsProvidedThenTheActionIsInvokedInOrderForEachEnumerationMember()
    {
        // Arrange
        int[] enumeration = [1, 2, 3];
        var invocations = new List<int>();

        void Action(int index, int value)
        {
            invocations.Add(value);
        }

        // Act
        enumeration.For(Action);

        // Assert
        _ = await Assert.That(invocations).IsEquivalentTo(enumeration);
    }

    [Test]
    public async Task GivenAnEnumerationWhenNoActionIsProvidedThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        int[] enumeration = [1, 2, 3];
        Action<int, int>? action = default;

        // Act
        Action act = () => enumeration.For(action!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(action), ForActionRequired);
    }

    [Test]
    public async Task GivenANullEnumerationWhenAnActionIsProvidedThenTheActionIsGracefullyIgnored()
    {
        // Arrange
        IEnumerable<int>? enumeration = default;
        bool wasInvoked = false;

        void Action(int index, int value)
        {
            wasInvoked = true;
        }

        // Act
        enumeration.For(Action);

        // Assert
        _ = await Assert.That(wasInvoked).IsFalse();
    }

    [Test]
    public async Task GivenANullEnumerationWhenNoActionIsProvidedThenNoArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<int>? enumeration = default;

        // Act
        Action act = () => enumeration.For(default!);

        // Assert
        _ = await Assert.That(act).ThrowsNothing();
    }
}