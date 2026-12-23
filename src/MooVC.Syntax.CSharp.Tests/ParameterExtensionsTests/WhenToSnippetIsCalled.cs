namespace MooVC.Syntax.CSharp.ParameterExtensionsTests;

using System;
using System.Collections.Immutable;
using MooVC.Syntax.CSharp.ParameterTests;
using static MooVC.Syntax.CSharp.Parameter_Resources;

public sealed class WhenToSnippetIsCalled
{
    private const string FirstName = "Bravo";
    private const string SecondName = "Alpha";
    private const string ThirdName = "Delta";
    private const string FourthName = "Charlie";

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task GivenEmptyArrayThenEmptySnippetReturned(bool isDefault)
    {
        // Arrange
        ImmutableArray<Parameter> parameters = isDefault
            ? default
            : [];

        // Act
        var snippet = parameters.ToSnippet(Parameter.Options.Camel);

        // Assert
        _ = await Assert.That(snippet).IsEqualTo(Snippet.Empty);
    }

    [Test]
    public async Task GivenNullOptionsThenAnExceptionIsThrown()
    {
        // Arrange
        ImmutableArray<Parameter> parameters = [ParameterTestsData.Create()];
        Parameter.Options? options = default;

        // Act
        Action act = () => _ = parameters.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToStringOptionsRequired.Format(typeof(Parameter)));
    }

    [Test]
    public async Task GivenValuesThenRequiredParameterOrderIsPreserved()
    {
        // Arrange
        Parameter noDefault = ParameterTestsData.Create(name: FirstName);
        Parameter withDefault = ParameterTestsData.Create(name: SecondName, @default: Snippet.From("42"));
        Parameter @params = ParameterTestsData.Create(name: ThirdName, modifier: Parameter.Modes.Params, type: typeof(Version[]));
        Parameter later = ParameterTestsData.Create(name: FourthName);

        ImmutableArray<Parameter> parameters = [withDefault, @params, later, noDefault];

        const string expected = "Version charlie, Version bravo, Version alpha = 42, params Version[] delta";

        // Act
        var snippet = parameters.ToSnippet(Parameter.Options.Camel);

        // Assert
        _ = await Assert.That(snippet.ToString()).IsEqualTo(expected);
    }
}