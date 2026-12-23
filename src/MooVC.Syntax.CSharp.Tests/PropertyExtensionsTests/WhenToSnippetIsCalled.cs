namespace MooVC.Syntax.CSharp.PropertyExtensionsTests;

using System;
using System.Collections.Immutable;
using MooVC.Syntax.CSharp.PropertyTests;
using static MooVC.Syntax.CSharp.Property_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Property> properties = isDefault
            ? default
            : [];

        // Act
        var snippet = properties.ToSnippet(Property.Options.Default);

        // Assert
        _ = await Assert.That(snippet).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullOptionsThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Property> properties = [PropertyTestsData.Create()];
        Property.Options? options = default;

        // Act
        Action act = () => _ = properties.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Property)));
    }

    [Test]
    public async Task GivenValuesThenTheyAreOrderedByStaticScopeExtensibilityAndName()
    {
        // Arrange
        Property staticProperty = PropertyTestsData.Create(name: "Beta", scope: Scopes.Public, type: typeof(int));
        Property publicVirtual = PropertyTestsData.Create(name: "Alpha", scope: Scopes.Public, type: typeof(Version));
        Property protectedVirtual = PropertyTestsData.Create(name: "Gamma", scope: Scopes.Protected, type: typeof(string));

        staticProperty.Extensibility = Modifiers.Static;
        publicVirtual.Extensibility = Modifiers.Virtual;
        protectedVirtual.Extensibility = Modifiers.Virtual;

        ImmutableArray<Property> properties =
        [
            publicVirtual,
            staticProperty,
            protectedVirtual,
        ];

        const string expected = """
            public static int Beta
            {
                get => value;
                init;
            }

            public virtual Version Alpha
            {
                get => value;
                init;
            }

            protected virtual string Gamma
            {
                get => value;
                init;
            }
            """;

        // Act
        var snippet = properties.ToSnippet(Property.Options.Default);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(expected);
    }
}