namespace MooVC.Syntax.CSharp.ConversionTests;

using static MooVC.Syntax.CSharp.Conversion_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenExplicitInputAndResultThenSignatureUsesConfiguredQualification()
    {
        // Arrange
        var subject = Conversion.Undefined
            .WithBody("return value.ToTotal();")
            .WithInput(parameter => parameter.Named("value").OfType(Symbol.Undefined.Named("Example.Amount")))
            .WithMode(Conversion.Types.Explicit)
            .WithResult(result => result.Named("Example.Total"));
        var options = Options.Default.WithTypes(types => types
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global)));
        const string expected = """
            public static explicit operator global::Example.Total(global::Example.Amount value)
            {
                return value.ToTotal();
            }
            """;

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenAnExplicitInputNameWithoutATypeThenDirectionDeterminesInputType()
    {
        // Arrange
        var subject = ConversionTestsData.Create(direction: Conversion.Intents.From).WithInput(parameter => parameter.Named("value"));
        var type = OperatorsTestsData.Create();

        // Act
        string result = subject.ToSnippet(Snippet.Options.Default, type);

        // Assert
        _ = await Assert.That(result).StartsWith("public static implicit operator Value(Other value)");
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Conversion subject = Conversion.Undefined;
        Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Conversion)));
    }

    [Test]
    public async Task GivenNullSnippetOptionsThenThrows()
    {
        // Arrange
        Conversion subject = Conversion.Undefined;
        Snippet.Options? options = default;
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();

        // Act
        Action act = () => _ = subject.ToSnippet(options!, type);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Conversion)));
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        Conversion subject = Conversion.Undefined;
        OperatorsTestsData.TestType? type = default;

        // Act
        Action act = () => _ = subject.ToSnippet(Snippet.Options.Default, type!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(type),
            ToSnippetTypeRequired.Format(nameof(Type), nameof(Conversion)));
    }
}