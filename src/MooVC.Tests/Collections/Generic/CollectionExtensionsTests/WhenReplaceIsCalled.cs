namespace MooVC.Collections.Generic.CollectionExtensionsTests;

using static MooVC.Collections.Generic.ICollectionExtensions_Resources;

public sealed class WhenReplaceIsCalled
{
    [Test]
    public async Task GivenAnEmptyItemListWhenTargetIsEmptyThenTargetRemainsEmpty()
    {
        // Arrange
        ICollection<int> actual = [];
        int[] items = [];

        // Act
        actual.Replace(items);

        // Assert
        _ = await Assert.That(actual).IsEmpty();
    }

    [Test]
    public async Task GivenAnEmptyItemListWhenTargetIsNotEmptyThenTargetBecomesEmpty()
    {
        // Arrange
        ICollection<int> actual = [1, 2, 3];
        int[] items = [];

        // Act
        actual.Replace(items);

        // Assert
        _ = await Assert.That(actual).IsEmpty();
    }

    [Test]
    public async Task GivenANullListThenNoArgumentNullExceptionIsThrown()
    {
        // Arrange
        ICollection<int> target = [];
        IEnumerable<int>? items = default;

        // Act
        Action act = () => target.Replace(items);

        // Assert
        _ = await Assert.That(act).ThrowsNothing();
    }

    [Test]
    public async Task GivenANullTargetThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        ICollection<int>? target = default;
        int[] items = [1, 2, 3];

        // Act
        Action act = () => target!.Replace(items);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(target), ReplaceTargetRequired);
    }

    [Test]
    public async Task GivenItemsWhenTheTargetIsEmptyThenTheItemsAreAddedToTheTarget()
    {
        // Arrange
        ICollection<int> actual = [];
        int[] expected = [1, 2, 3];

        // Act
        actual.Replace(expected);

        // Assert
        _ = await Assert.That(actual).IsEquivalentTo(expected);
    }

    [Test]
    public async Task GivenItemsWhenTheTargetIsNotEmptyThenTheItemsAreAddedToTheTargetAndTheExistingEntriesAreRemoved()
    {
        // Arrange
        ICollection<int> actual = [1, 2, 3];
        int[] expected = [4, 5, 6];

        // Act
        actual.Replace(expected);

        // Assert
        _ = await Assert.That(actual).IsEquivalentTo(expected);
    }
}