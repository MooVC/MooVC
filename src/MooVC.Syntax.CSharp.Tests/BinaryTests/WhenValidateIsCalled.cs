namespace MooVC.Syntax.CSharp.BinaryTests;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static MooVC.Syntax.CSharp.Binary_Resources;

public sealed class WhenValidateIsCalled
{
    [Test]
    public async Task GivenBodyThenValidationSucceeds()
    {
        // Arrange
        Binary subject = BinaryTestsData.Create();
        var context = new ValidationContext(subject);
        var results = new List<ValidationResult>();

        // Act
        bool valid = Validator.TryValidateObject(subject, context, results, validateAllProperties: true);

        // Assert
        _ = await Assert.That(valid).IsTrue();
        _ = await Assert.That(results).IsEmpty();
    }

    [Test]
    public async Task GivenNullValidationContextThenThrowsBeforeEnumeration()
    {
        // Arrange
        Binary subject = Binary.Undefined;
        ValidationContext? validationContext = default;

        // Act
        Action act = () => _ = subject.Validate(validationContext!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(validationContext), ValidateContextRequired);
    }

    [Test]
    public async Task GivenUndefinedThenValidationErrorReturned()
    {
        // Arrange
        Binary subject = Binary.Undefined;
        var context = new ValidationContext(subject);
        var results = new List<ValidationResult>();

        // Act
        bool valid = Validator.TryValidateObject(subject, context, results, validateAllProperties: true);

        // Assert
        _ = await Assert.That(valid).IsFalse();
        _ = await Assert.That(results).HasSingleItem();
        _ = await Assert.That(results[0].MemberNames).Contains(nameof(Binary.Body));
        _ = await Assert.That(results[0].ErrorMessage).IsNotNull().And.IsNotEmpty();
    }
}