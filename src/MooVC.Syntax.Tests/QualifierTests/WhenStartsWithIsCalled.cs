namespace MooVC.Syntax.QualifierTests;

using static MooVC.Syntax.Qualifier_Resources;

public sealed class WhenStartsWithIsCalled
{
    [Test]
    public async Task GivenNullOtherThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier subject = "MooVC.Syntax";
        Qualifier? other = default;
        string expected = StartsWithOtherRequired.Format(typeof(Qualifier));

        // Act
        Action action = () => subject.StartsWith(other!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(action, nameof(other), expected);
    }

    [Test]
    [Arguments("MooVC.Syntax.CSharp", "MooVC.Syntax", true)]
    [Arguments("MooVC.Syntax", "MooVC.Syntax", true)]
    [Arguments("MooVC.Syntax", "", true)]
    [Arguments("", "MooVC", false)]
    [Arguments("MooVC.Syntax", "MooVC.Syntax.CSharp", false)]
    [Arguments("MooVC.Syntax", "Mu.Syntax", false)]
    public async Task GivenQualifierThenResultIndicatesWhetherPrefixMatches(string value, string prefix, bool expected)
    {
        // Arrange
        Qualifier subject = value;
        Qualifier other = prefix;

        // Act
        bool result = subject.StartsWith(other);

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }
}