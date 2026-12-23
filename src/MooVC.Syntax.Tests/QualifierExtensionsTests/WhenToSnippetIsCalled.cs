namespace MooVC.Syntax.QualifierExtensionsTests;

using System;
using System.Collections.Immutable;
using Light.GuardClauses.Exceptions;
using static MooVC.Syntax.QualifierExtensions_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string FirstQualifier = "MooVC.Sandbox";
    private const string SecondQualifier = "MooVC.Core";

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Qualifier> qualifiers = isDefault
            ? default
            : [];

        // Act
        var snippet = qualifiers.ToSnippet(Snippet.Options.Default);

        // Assert
        _ = await Assert.That(snippet).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullOptionsThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Qualifier> qualifiers = [FirstQualifier];
        Snippet.Options? options = default;

        // Act
        Action act = () => qualifiers.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), RenderOptionsRequired);
    }

    [Test]
    public async Task GivenValuesThenTheyAreOrderedAlphabetically()
    {
        // Arrange
        ImmutableArray<Qualifier> qualifiers = [FirstQualifier, SecondQualifier];

        const string expected = """
            MooVC.Core
            MooVC.Sandbox
            """;

        // Act
        var snippet = qualifiers.ToSnippet(Snippet.Options.Default);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenNullQualifierThenExistingItemExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Qualifier> usings = [null!];

        // Act
        Action act = () => usings.ToSnippet(Snippet.Options.Default);

        // Assert
        await GuardAssert.Throws<ExistingItemException>(act, nameof(usings), RenderUsingsRequired);
    }
}