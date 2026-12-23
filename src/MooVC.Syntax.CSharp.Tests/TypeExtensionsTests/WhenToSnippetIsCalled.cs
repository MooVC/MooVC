namespace MooVC.Syntax.CSharp.TypeExtensionsTests;

using System.Collections.Immutable;
using MooVC.Syntax.CSharp;
using static MooVC.Syntax.CSharp.Type_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Type> types = isDefault
            ? default
            : [];

        // Act
        var snippet = types.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(snippet).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        ImmutableArray<Type> types = [OperatorsTestsData.Create("Alpha")];
        Type.Options? options = default;

        // Act
        Action act = () => _ = types.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Type)));
    }

    [Test]
    public async Task GivenValuesThenOrderedSnippetReturned()
    {
        // Arrange
        ImmutableArray<Type> types =
        [
            OperatorsTestsData.Create("Gamma"),
            OperatorsTestsData.Create("Alpha"),
            OperatorsTestsData.Create("Beta"),
        ];

        const string expected = """
            Alpha

            Beta

            Gamma
            """;

        // Act
        var snippet = types.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(expected);
    }
}