namespace MooVC.Syntax.CSharp.UnionTests;

public sealed class WhenEqualsUnionIsCalled
{
    [Test]
    public async Task GivenDifferentCasesThenReturnsFalse()
    {
        // Arrange
        Union left = Type.New<Union>().Named("Identifier").WithCases(typeof(int), typeof(string));
        Union right = Type.New<Union>().Named("Identifier").WithCases(typeof(long), typeof(string));

        // Act
        bool result = left.Equals(right);

        // Assert
        _ = await Assert.That(result).IsFalse();
    }

    [Test]
    public async Task GivenEquivalentCasesThenReturnsTrueAndHashCodesMatch()
    {
        // Arrange
        Union left = Type.New<Union>().Named("Identifier").WithCases(typeof(int), typeof(string));
        Union right = Type.New<Union>().Named("Identifier").WithCases(typeof(int), typeof(string));

        // Act
        bool result = left.Equals(right);

        // Assert
        _ = await Assert.That(result).IsTrue();
        _ = await Assert.That(left.GetHashCode()).IsEqualTo(right.GetHashCode());
    }
}