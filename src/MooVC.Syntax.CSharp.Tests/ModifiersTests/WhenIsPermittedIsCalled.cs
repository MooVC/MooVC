namespace MooVC.Syntax.CSharp.ModifiersTests;

using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.CSharp.Modifiers_Resources;

public sealed class WhenIsPermittedIsCalled
{
    [Test]
    public async Task GivenNullModifierInArrayThenThrows()
    {
        // Arrange
        Modifiers subject = Modifiers.Static;
        Modifiers[] permissable = [null!];

        // Act
        Action act = () => _ = subject.IsPermitted(permissable);

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(permissable), PermittedModifiersRequired);
    }

    [Test]
    public async Task GivenNullModifiersThenThrows()
    {
        // Arrange
        Modifiers subject = Modifiers.Static;
        Modifiers[]? permissable = default;

        // Act
        Action act = () => _ = subject.IsPermitted(permissable!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(permissable), PermittedModifiersRequired);
    }

    [Test]
    public async Task GivenPermittedValuesThenReturnsTrue()
    {
        // Arrange
        Modifiers subject = Modifiers.Static;

        // Act
        bool result = subject.IsPermitted(Modifiers.Abstract, Modifiers.Static);

        // Assert
        _ = await Assert.That(result).IsTrue();
    }

    [Test]
    public async Task GivenUnpermittedValuesThenReturnsFalse()
    {
        // Arrange
        Modifiers subject = Modifiers.Virtual;

        // Act
        bool result = subject.IsPermitted(Modifiers.Override, Modifiers.Sealed);

        // Assert
        _ = await Assert.That(result).IsFalse();
    }
}