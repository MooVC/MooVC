namespace MooVC.Linq.IEnumerableExtensionsTests;

using static MooVC.Linq.IEnumerableExtensions_Resources;

public sealed class WhenHasAnyIsCalled
{
    [Test]
    public async Task GivenANullPredicateThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<int> source = [];
        Func<int, bool>? predicate = default;

        // Act
        Action act = () => source.HasAny(predicate!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(predicate), HasAnyPredicateRequired);
    }

    [Test]
    public async Task GivenAnEmptySourceAndAPredicateThenANegativeResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = [];

        // Act
        bool hasAny = source.HasAny(predicate => true);

        // Assert
        _ = await Assert.That(hasAny).IsFalse();
    }

    [Test]
    public async Task GivenAnEmptySourceThenANegativeResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = [];

        // Act
        bool hasAny = source.HasAny();

        // Assert
        _ = await Assert.That(hasAny).IsFalse();
    }

    [Test]
    public async Task GivenAnPopulatedSourceAndAFailingPredicateThenANegativeResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = new int[1];

        // Act
        bool hasAny = source.HasAny(predicate => false);

        // Assert
        _ = await Assert.That(hasAny).IsFalse();
    }

    [Test]
    public async Task GivenAnPopulatedSourceAndAPassingPredicateThenAPositiveResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = new int[1];

        // Act
        bool hasAny = source.HasAny(predicate => true);

        // Assert
        _ = await Assert.That(hasAny).IsTrue();
    }

    [Test]
    public async Task GivenAnPopulatedSourceThenAPositiveResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = new int[1];

        // Act
        bool hasAny = source.HasAny();

        // Assert
        _ = await Assert.That(hasAny).IsTrue();
    }

    [Test]
    public async Task GivenAnPopulatedSourceWithMultipleElementsThenAPositiveResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = new int[3];

        // Act
        bool hasAny = source.HasAny();

        // Assert
        _ = await Assert.That(hasAny).IsTrue();
    }

    [Test]
    public async Task GivenANullSourceAndAPredicateThenANegativeResponseIsReturned()
    {
        // Arrange
        IEnumerable<int>? source = default;

        // Act
        bool hasAny = source.HasAny(predicate => true);

        // Assert
        _ = await Assert.That(hasAny).IsFalse();
    }

    [Test]
    public async Task GivenANullSourceThenANegativeResponseIsReturned()
    {
        // Arrange
        IEnumerable<int>? source = default;

        // Act
        bool hasAny = source.HasAny();

        // Assert
        _ = await Assert.That(hasAny).IsFalse();
    }
}