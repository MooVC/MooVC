namespace MooVC.Syntax.CSharp.UnionTests;

public sealed class WhenWithCasesIsCalled
{
    [Test]
    public async Task GivenExistingCasesThenNewCasesAreAppendedWithoutChangingTheOriginal()
    {
        // Arrange
        Symbol dog = Symbol.Undefined.Named("Dog");
        Symbol cat = Symbol.Undefined.Named("Cat");
        Symbol rabbit = Symbol.Undefined.Named("Rabbit");
        Union original = Type.New<Union>().Named("Pet").WithCases(dog);

        // Act
        Union result = original.WithCases(cat, rabbit);

        // Assert
        _ = await Assert.That(result).IsNotStrictlyEqualTo(original);
        _ = await Assert.That(original.Cases).IsEquivalentTo([dog]);
        _ = await Assert.That(result.Cases).IsEquivalentTo([dog, cat, rabbit]);
    }
}