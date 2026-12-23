namespace MooVC.Syntax.IdentifierTests;

using static MooVC.Syntax.Identifier;
using static MooVC.Syntax.Identifier_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string Mixed = "myValue";
    private const string MultiWord = "MyValue";

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        var subject = new Identifier(MultiWord);
        Options? options = default;
        string expected = ToSnippetOptionsRequired.Format(typeof(Identifier));

        // Act
        Action act = () => subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(options), expected);
    }

    [Test]
    public async Task GivenOptionsWithCamelCasingThenReturnsCamelCasedValue()
    {
        // Arrange
        var subject = new Identifier(MultiWord);

        Options options = new Options()
            .WithCasing(Casing.Camel);

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("myValue");
    }

    [Test]
    public async Task GivenOptionsWithKebabCasingThenReturnsKebabCasedValue()
    {
        // Arrange
        var subject = new Identifier(MultiWord);

        Options options = new Options()
            .WithCasing(Casing.Kebab);

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("my-value");
    }

    [Test]
    public async Task GivenOptionsWithPascalCasingThenReturnsPascalCasedValue()
    {
        // Arrange
        var subject = new Identifier(Mixed);

        Options options = new Options()
            .WithCasing(Casing.Pascal);

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("MyValue");
    }

    [Test]
    public async Task GivenOptionsWithSnakeCasingThenReturnsSnakeCasedValue()
    {
        // Arrange
        var subject = new Identifier(MultiWord);

        Options options = new Options()
            .WithCasing(Casing.Snake);

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("my_value");
    }

    [Test]
    public async Task GivenUnsupportedCasingThenNotSupportedExceptionIsThrown()
    {
        // Arrange
        const string UnsupportedCasing = "Title";
        var subject = new Identifier(MultiWord);
        Options options = new Options().WithCasing(UnsupportedCasing);

        // Act
        Action act = () => subject.ToSnippet(options);

        // Assert
        NotSupportedException exception = await Assert.That(act).ThrowsExactly<NotSupportedException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(ToStringCasingNotSupported.Format(options.Casing, nameof(Identifier)));
    }
}