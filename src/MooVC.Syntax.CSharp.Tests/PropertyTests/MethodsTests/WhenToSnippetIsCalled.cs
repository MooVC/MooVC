namespace MooVC.Syntax.CSharp.PropertyTests.MethodsTests;

using static MooVC.Syntax.CSharp.Property_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenAutoImplementedMembersThenStubIsReturned()
    {
        // Arrange
        var subject = new Property.Methods();

        // Act
        string representation = subject.ToSnippet(Property.Options.Default, Scopes.Public);

        // Assert
        _ = await Assert.That(representation).IsEqualTo("get; init;");
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        var subject = new Property.Methods();
        Snippet.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!, Scopes.Public);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            MethodsToStringOptionsRequired.Format(typeof(Property.Methods)));
    }

    [Test]
    public async Task GivenNullScopeThenThrows()
    {
        // Arrange
        var subject = new Property.Methods();
        Scopes? scope = default;

        // Act
        Action act = () => _ = subject.ToSnippet(Snippet.Options.Default, scope!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(scope), AccessorScopeRequired);
    }

    [Test]
    public async Task GivenReadOnlyLambdaThenGetterBodyIsReturned()
    {
        // Arrange
        var subject = new Property.Methods
        {
            Get = Snippet.From("value;"),
            Set = new()
            {
                Mode = Property.Methods.Setter.Modes.ReadOnly,
            },
        };

        // Act
        string representation = subject.ToSnippet(Property.Options.Default, Scopes.Public);

        // Assert
        _ = await Assert.That(representation).IsEqualTo("value;");
    }

    [Test]
    public async Task GivenScopedSetterThenScopeIsIncluded()
    {
        // Arrange
        var subject = new Property.Methods
        {
            Get = Snippet.From("value;"),
            Set = new()
            {
                Behaviour = Snippet.From("_value = value;"),
                Scope = Scopes.Private,
            },
        };

        // Act
        string representation = subject.ToSnippet(Property.Options.Default, Scopes.Public);

        // Assert
        _ = await Assert.That(representation).Contains("private init");
        _ = await Assert.That(representation).Contains("get => value;");
    }
}