namespace MooVC.Syntax.QualifierTests;

using System.Collections.Immutable;
using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToSegmentArrayIsCalled
{
    private static readonly Name _alpha = new("Alpha");
    private static readonly Name _beta = new("Beta");

    [Test]
    public async Task GivenNullQualifierThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Qualifier), typeof(Name[]));

        // Act
        Action act = () => _ = (Name[])from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }

    [Test]
    public async Task GivenQualifierThenSegmentsAreReturned()
    {
        // Arrange
        ImmutableArray<Name> value = [_alpha, _beta];
        var qualifier = new Qualifier(value);

        // Act
        Name[] result = qualifier;

        // Assert
        _ = await Assert.That(result).IsEquivalentTo([.. value]);
    }
}