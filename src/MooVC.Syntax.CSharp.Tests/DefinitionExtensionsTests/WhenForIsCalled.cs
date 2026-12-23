namespace MooVC.Syntax.CSharp.DefinitionExtensionsTests;

using static MooVC.Syntax.CSharp.DefinitionExtensions_Resources;

public sealed class WhenForIsCalled
{
    private const string ClassName = "Sample";

    [Test]
    public async Task GivenBuilderThenAssignsBuiltType()
    {
        // Arrange
        var subject = new Definition();

        // Act
        Definition result = subject.For<Class>(@class => @class.Named(ClassName));

        // Assert
        _ = await Assert.That(result.Type).IsTypeOf<Class>();

        var type = (Class)result.Type;

        _ = await Assert.That(type.Declaration.Name.ToString()).IsEqualTo(ClassName);
    }

    [Test]
    public async Task GivenNoBuilderThenThrowsArgumentNullException()
    {
        // Arrange
        var subject = new Definition();
        Func<Class, Class>? builder = default;

        // Act
        Action act = () => _ = subject.For(builder!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(builder), ConfigureBuilderRequired);
    }

    [Test]
    public async Task GivenNullDefinitionThenThrows()
    {
        // Arrange
        Definition? definition = default;

        // Act
        Action act = () => _ = definition!.For<Class>(@class => @class);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(definition), ConfigureDefinitionRequired);
    }
}