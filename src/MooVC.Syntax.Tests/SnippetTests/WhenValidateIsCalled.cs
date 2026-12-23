namespace MooVC.Syntax.SnippetTests;

using System.ComponentModel.DataAnnotations;
using static MooVC.Syntax.Snippet_Resources;

public sealed class WhenValidateIsCalled
{
    [Test]
    public async Task GivenLineCountChangedBeforeEnumerationThenUsesUpdatedCount()
    {
        // Arrange
        const int RequiredLines = 1;
        Snippet subject = Snippet.Empty;
        var validationContext = new ValidationContext(subject);

        // Act
        IEnumerable<ValidationResult> validation = subject.Validate(validationContext);
        validationContext.Items[nameof(Snippet.Lines)] = RequiredLines;
        ValidationResult[] results = [.. validation];

        // Assert
        _ = await Assert.That(results).HasSingleItem();
        _ = await Assert.That(results[0].MemberNames).Contains(nameof(Snippet.Lines));
        _ = await Assert.That(results[0].ErrorMessage).IsEqualTo(ValidateLinesMismatch.Format(nameof(Snippet.Lines), subject.Lines, RequiredLines));
    }

    [Test]
    public async Task GivenNullContextThenThrowsBeforeEnumeration()
    {
        // Arrange
        Snippet subject = Snippet.Empty;
        ValidationContext? validationContext = default;

        // Act
        Action act = () => subject.Validate(validationContext!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(validationContext), ValidateContextRequired);
    }
}