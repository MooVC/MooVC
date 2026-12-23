namespace MooVC.Syntax.QualifierTests;

using static MooVC.Syntax.Qualifier_Resources;

public sealed class WhenAppendIsCalled
{
    [Test]
    public async Task GivenNullSegmentThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier subject = Qualifier.Unqualified;
        Name? segment = default;
        string expected = AppendSegmentRequired.Format(typeof(Name));

        // Act
        Action act = () => subject.Append(segment!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(segment), expected);
    }

    [Test]
    public async Task GivenUnnamedSegmentThenArgumentExceptionIsThrown()
    {
        // Arrange
        Qualifier subject = Qualifier.Unqualified;
        Name segment = Name.Unnamed;
        string expected = AppendSegmentRequired.Format(typeof(Name));

        // Act
        Action act = () => subject.Append(segment);

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(segment), expected);
    }
}