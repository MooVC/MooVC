namespace MooVC.Linq.IEnumerableExtensionsTests;

using static MooVC.Linq.IEnumerableExtensions_Resources;

public sealed class WhenIsEmptyIsCalled
{
    [Test]
    public async Task GivenANullSourceThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerable<int>? source = default;

        // Act
        Action act = () => source!.IsEmpty();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(source), IsEmptySourceRequired);
    }

    [Test]
    public async Task GivenAnEmptySourceThenAPositiveResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = [];

        // Act
        bool isEmpty = source.IsEmpty();

        // Assert
        _ = await Assert.That(isEmpty).IsTrue();
    }

    [Test]
    public async Task GivenAPopulatedSourceWithMultipleElementsThenANegativeResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = new int[3];

        // Act
        bool isEmpty = source.IsEmpty();

        // Assert
        _ = await Assert.That(isEmpty).IsFalse();
    }

    [Test]
    public async Task GivenAPopulatedSourceWithSingleElementThenANegativeResponseIsReturned()
    {
        // Arrange
        IEnumerable<int> source = new int[1];

        // Act
        bool isEmpty = source.IsEmpty();

        // Assert
        _ = await Assert.That(isEmpty).IsFalse();
    }
}