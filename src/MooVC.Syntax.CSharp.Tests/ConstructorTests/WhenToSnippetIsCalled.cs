namespace MooVC.Syntax.CSharp.ConstructorTests;

using MooVC.Syntax.CSharp.ParameterTests;
using static MooVC.Syntax.CSharp.Constructor_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenBodyThenBlockIsRendered()
    {
        // Arrange
        Parameter[] parameters =
        [
            ParameterTestsData.Create(),
        ];

        Constructor subject = ConstructorTestsData.Create(
            body: Snippet.From("Initialize();"),
            parameters: [.. parameters]);

        Type type = ConstructorTestsData.CreateType();

        // Act
        string representation = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        string expected = """
            public Widget(Version value)
            {
                Initialize();
            }
            """;

        _ = await Assert.That(representation).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenNullConstructThenThrows()
    {
        // Arrange
        Constructor subject = ConstructorTestsData.Create();
        Type? type = default;

        // Act
        Action act = () => _ = subject.ToSnippet(Type.Options.Default, type!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(type),
            ToStringTypeRequired.Format(nameof(Type), nameof(Constructor)));
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Constructor subject = ConstructorTestsData.Create();
        Type type = ConstructorTestsData.CreateType();
        Type.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!, type);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Constructor)));
    }

    [Test]
    public async Task GivenUndefinedConstructorThenEmptyReturned()
    {
        // Arrange
        Constructor subject = Constructor.Undefined;
        Type type = ConstructorTestsData.CreateType();

        // Act
        string result = subject.ToSnippet(Type.Options.Default, type);

        // Assert
        _ = await Assert.That(result).IsEmpty();
    }
}