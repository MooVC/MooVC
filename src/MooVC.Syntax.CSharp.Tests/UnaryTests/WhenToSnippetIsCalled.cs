namespace MooVC.Syntax.CSharp.UnaryTests;

using static MooVC.Syntax.CSharp.Unary_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenExplicitOperandAndResultTypesThenSignatureUsesConfiguredQualification()
    {
        // Arrange
        var subject = Unary.Undefined
            .WithBody("return operand.Negate();")
            .WithOperand(parameter => parameter.Named("operand").OfType(Symbol.Undefined.Named("Example.Amount")))
            .WithOperator(Unary.Types.Minus)
            .WithResult(result => result.Named("Example.Total"));
        var options = Options.Default.WithTypes(types => types
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global)));
        const string expected = """
            public static global::Example.Total operator -(global::Example.Amount operand)
            {
                return operand.Negate();
            }
            """;

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Unary subject = Unary.Undefined;
        Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Unary)));
    }

    [Test]
    public async Task GivenNullSnippetOptionsThenThrows()
    {
        // Arrange
        Unary subject = Unary.Undefined;
        Snippet.Options? options = default;
        OperatorsTestsData.TestType type = OperatorsTestsData.Create();

        // Act
        Action act = () => _ = subject.ToSnippet(options!, type);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Unary)));
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        Unary subject = Unary.Undefined;
        OperatorsTestsData.TestType? type = default;

        // Act
        Action act = () => _ = subject.ToSnippet(Snippet.Options.Default, type!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(type),
            ToSnippetTypeRequired.Format(nameof(Type), nameof(Unary)));
    }
}