namespace MooVC.Syntax.CSharp.FieldTests;

using MooVC.Syntax.CSharp.SymbolTests;
using static MooVC.Syntax.CSharp.Field_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenFieldWithDefaultThenSignatureIncludesAssignment()
    {
        // Arrange
        Field subject = FieldTestsData.Create(
            @default: Snippet.From("default"),
            isReadOnly: false,
            isStatic: true,
            name: FieldTestsData.DefaultName,
            scope: Scopes.Public,
            type: SymbolTestsData.Create("Result"));

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(result).IsEqualTo("public static Result Value = default;");
    }

    [Test]
    public async Task GivenNullOptionsThenThrows()
    {
        // Arrange
        Field subject = FieldTestsData.Create();
        Type.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Field)));
    }

    [Test]
    public async Task GivenUndefinedFieldThenEmptyReturned()
    {
        // Arrange
        Field subject = Field.Undefined;

        // Act
        string result = subject.ToSnippet(Type.Options.Default);

        // Assert
        _ = await Assert.That(result).IsEmpty();
    }
}