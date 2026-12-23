namespace MooVC.Syntax.CSharp.DirectiveTests;

using static MooVC.Syntax.CSharp.Directive_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullAliasThenThrows()
    {
        // Arrange
        const string importedNamespace = "MooVC.Syntax";
        (string Alias, Qualifier Qualifier) directive = (null!, importedNamespace);

        // Act
        Action act = () => _ = (Directive)directive;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(directive)}.{nameof(directive.Alias)}",
            DirectiveAliasRequired);
    }

    [Test]
    public async Task GivenNullQualifierThenThrows()
    {
        // Arrange
        (string Alias, Qualifier Qualifier) directive = (nameof(Directive), null!);

        // Act
        Action act = () => _ = (Directive)directive;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(directive)}.{nameof(directive.Qualifier)}",
            DirectiveQualifierRequired);
    }
}