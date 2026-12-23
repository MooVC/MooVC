namespace MooVC.Syntax.QualifierTests;

using System.Collections.Immutable;
using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorToStringIsCalled
{
    private const string First = "System";
    private const string Second = "Collections";

    [Test]
    public async Task GivenNullSubjectThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier? from = default;
        string expected = ConversionSourceRequired.Format(typeof(Qualifier), typeof(string));

        // Act
        Action act = () => _ = (string)from!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(from), expected);
    }

    [Test]
    public async Task GivenQualifierThenStringMatchesToString()
    {
        // Arrange
        Qualifier subject = ImmutableArray.Create(
            new Name(First),
            new Name(Second));

        // Act
        string result = subject;

        // Assert
        _ = await Assert.That(result).IsEqualTo(subject.ToString());
    }
}