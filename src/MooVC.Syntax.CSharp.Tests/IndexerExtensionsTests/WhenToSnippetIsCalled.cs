namespace MooVC.Syntax.CSharp.IndexerExtensionsTests;

using System;
using System.Collections.Immutable;
using MooVC.Syntax.CSharp.IndexerTests;
using static MooVC.Syntax.CSharp.Indexer_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Indexer> indexers = isDefault
            ? default
            : [];

        // Act
        var snippet = indexers.ToSnippet(Indexer.Options.Default);

        // Assert
        _ = await Assert.That(snippet).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullOptionsThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Indexer> indexers = [IndexerTestsData.Create()];
        Indexer.Options? options = default;

        // Act
        Action act = () => _ = indexers.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Indexer)));
    }

    [Test]
    public async Task GivenValuesThenTheyAreOrderedByScopeExtensibilityParameterAndResult()
    {
        // Arrange
        Indexer publicVirtual = IndexerTestsData.Create(
            parameter: new Parameter { Name = "Beta", Type = typeof(Version) },
            result: new Result { Type = new() { Name = "int" } });

        Indexer publicStatic = IndexerTestsData.Create(
            parameter: new Parameter { Name = "Alpha", Type = typeof(Version) },
            result: new Result { Type = new() { Name = "string" } });

        Indexer protectedVirtual = IndexerTestsData.Create(
            parameter: new Parameter { Name = "Gamma", Type = typeof(Version) },
            result: new Result { Type = new() { Name = "int" } },
            scope: Scopes.Protected);

        publicVirtual.Extensibility = Modifiers.Virtual;
        publicStatic.Extensibility = Modifiers.Static;
        protectedVirtual.Extensibility = Modifiers.Virtual;

        ImmutableArray<Indexer> indexers =
        [
            protectedVirtual,
            publicVirtual,
            publicStatic,
        ];

        const string expected = """
            public static string this[Version alpha] { get; }

            public virtual int this[Version beta] { get; }

            protected virtual int this[Version gamma] { get; }
            """;

        // Act
        var snippet = indexers.ToSnippet(Indexer.Options.Default);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(expected);
    }
}