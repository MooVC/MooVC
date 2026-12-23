namespace MooVC.Syntax.QualifierTests;

using static MooVC.Syntax.Qualifier_Resources;

public sealed class WhenPrependIsCalled
{
    [Test]
    public async Task GivenNullSegmentThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Qualifier subject = Qualifier.Unqualified;
        Name? segment = default;
        string expected = PrependSegmentRequired.Format(typeof(Name));

        // Act
        Action act = () => subject.Prepend(segment!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(segment), expected);
    }

    [Test]
    public async Task GivenUnnamedSegmentThenArgumentExceptionIsThrown()
    {
        // Arrange
        Qualifier subject = Qualifier.Unqualified;
        Name segment = Name.Unnamed;
        string expected = PrependSegmentRequired.Format(typeof(Name));

        // Act
        Action act = () => subject.Prepend(segment);

        // Assert
        await GuardAssert.Throws<ArgumentException>(act, nameof(segment), expected);
    }
}