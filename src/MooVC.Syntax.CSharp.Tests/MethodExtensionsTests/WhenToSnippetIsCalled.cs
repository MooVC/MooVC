namespace MooVC.Syntax.CSharp.MethodExtensionsTests;

using System;
using System.Collections.Immutable;
using MooVC.Syntax.CSharp.MethodTests;
using static MooVC.Syntax.CSharp.Method_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Method> methods = isDefault
            ? default
            : [];

        // Act
        var snippet = methods.ToSnippet(Method.Options.Default);

        // Assert
        _ = await Assert.That(snippet).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullOptionsThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Method> methods = [MethodTestsData.Create()];
        Method.Options? options = default;

        // Act
        Action act = () => _ = methods.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Method)));
    }

    [Test]
    public async Task GivenValuesThenTheyAreOrderedByStaticScopeAndExtensibility()
    {
        // Arrange
        Method staticMethod = MethodTestsData.Create(
            name: new Declaration { Name = "Beta" },
            scope: Scopes.Public,
            result: new Result { Type = typeof(int) }.AsTask(),
            body: Snippet.From("return 1;"));

        Method publicVirtual = MethodTestsData.Create(
            name: new Declaration { Name = "Alpha" },
            scope: Scopes.Public,
            result: Result.Void,
            body: Snippet.From("return;"));

        Method protectedVirtual = MethodTestsData.Create(
            name: new Declaration { Name = "Gamma" },
            scope: Scopes.Protected,
            body: Snippet.From("return 3;"));

        staticMethod.Extensibility = Modifiers.Static;
        publicVirtual.Extensibility = Modifiers.Virtual;
        protectedVirtual.Extensibility = Modifiers.Virtual;

        ImmutableArray<Method> methods =
        [
            publicVirtual,
            protectedVirtual,
            staticMethod,
        ];

        const string expected = """
            public static async Task<int> Beta(int value)
            {
                return 1;
            }

            public virtual void Alpha(int value)
            {
                return;
            }

            protected virtual string Gamma(int value)
            {
                return 3;
            }
            """;

        // Act
        var snippet = methods.ToSnippet(Method.Options.Default);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(expected);
    }
}