namespace MooVC.Syntax.CSharp.ArgumentTests;

using System;
using static MooVC.Syntax.CSharp.Argument_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string Name = "Value";
    private const string Value = "42";

    [Test]
    public async Task GivenModifierThenModifierIsPrefixed()
    {
        // Arrange
        var subject = new Argument
        {
            Modifier = Argument.Modes.Ref,
            Name = new(Name),
            Value = Snippet.From(Value),
        };

        var options = new Argument.Options
        {
            Naming = Variable.Options.Camel,
            Formatter = Argument.Options.Formatters.Call,
        };

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("value: ref 42");
    }

    [Test]
    public async Task GivenNamedValueThenAppliesFormatterAndNaming()
    {
        // Arrange
        var subject = new Argument
        {
            Name = new(Name),
            Value = Snippet.From(Value),
        };

        var options = new Argument.Options
        {
            Naming = Variable.Options.Camel,
            Formatter = Argument.Options.Formatters.Call,
        };

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("value: 42");
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        var subject = new Argument { Name = "Value" };
        Argument.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Argument)));
    }
}