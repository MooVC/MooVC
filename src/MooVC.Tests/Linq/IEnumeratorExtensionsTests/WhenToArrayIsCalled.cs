namespace MooVC.Linq.IEnumeratorExtensionsTests;

using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using static MooVC.Linq.IEnumeratorExtensions_Resources;

public sealed class WhenToArrayIsCalled
{
    [Test]
    public async Task GivenAGenericEnumeratorWhenNotEmptyThenAnArrayIsReturned()
    {
        // Arrange
        int[] expected = [4, 5, 6];
        var list = new List<int>(expected);
        IEnumerator<int> enumerator = list.GetEnumerator();

        // Act
        int[] actual = enumerator.ToArray();

        // Assert
        _ = await Assert.That(actual).IsEquivalentTo(expected);
    }

    [Test]
    [SuppressMessage("Minor Bug", "S4158:Empty collections should not be accessed or iterated", Justification = "It is the objective of the test.")]
    public async Task GivenAnEmptyEnumeratorThenAnEmptyArrayIsReturned()
    {
        // Arrange
        var list = new List<int>();
        IEnumerator enumerator = list.GetEnumerator();

        // Act
        object[] actual = enumerator.ToArray();

        // Assert
        _ = await Assert.That(actual).IsEmpty();
    }

    [Test]
    [SuppressMessage("Minor Bug", "S4158:Empty collections should not be accessed or iterated", Justification = "It is the objective of the test.")]
    public async Task GivenAnEmptyGenericEnumeratorThenAnEmptyArrayIsReturned()
    {
        // Arrange
        var list = new List<int>();
        IEnumerator<int> enumerator = list.GetEnumerator();

        // Act
        int[] actual = enumerator.ToArray();

        // Assert
        _ = await Assert.That(actual).IsEmpty();
    }

    [Test]
    public async Task GivenANonGenericEnumeratorWhenNotEmptyThenAnArrayIsReturned()
    {
        // Arrange
        int[] values = [1, 2, 3];
        object[] expected = [.. values.Cast<object>()];
        var list = new List<int>(values);
        IEnumerator enumerator = list.GetEnumerator();

        // Act
        object[] actual = enumerator.ToArray();

        // Assert
        _ = await Assert.That(actual).IsEquivalentTo(expected);
    }

    [Test]
    public async Task GivenANullEnumeratorThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerator? enumerator = default;

        // Act
        Action act = () => enumerator!.ToArray();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(enumerator), PerformToArrayEnumeratorRequired);
    }

    [Test]
    public async Task GivenANullGenericEnumeratorThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        IEnumerator<int>? enumerator = default;

        // Act
        Action act = () => enumerator!.ToArray();

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(enumerator), PerformToArrayEnumeratorRequired);
    }
}