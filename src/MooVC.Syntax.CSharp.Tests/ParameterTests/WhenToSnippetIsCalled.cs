namespace MooVC.Syntax.CSharp.ParameterTests;

using static MooVC.Syntax.CSharp.Parameter_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenOptionsNotProvidedThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Parameter parameter = ParameterTestsData.Create();
        Parameter.Options? options = default;

        // Act
        Action act = () => _ = parameter.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToStringOptionsRequired.Format(typeof(Parameter)));
    }

    [Test]
    public async Task GivenOptionsThenReturnsParameterStringUsingNaming()
    {
        // Arrange
        Parameter parameter = ParameterTestsData.Create(name: "Value", type: typeof(string));

        var options = new Parameter.Options
        {
            Naming = Variable.Options.Camel,
        };

        // Act
        string result = parameter.ToSnippet(options);

        // Assert
        _ = await Assert.That(result).IsEqualTo("string value");
    }
}