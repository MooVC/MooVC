namespace MooVC.Syntax.CSharp.FieldTests;

using static MooVC.Syntax.CSharp.Field_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullNameThenThrows()
    {
        // Arrange
        (Variable Name, Symbol Type) field = (null!, Symbol.Undefined);

        // Act
        Action act = () => _ = (Field)field;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(field)}.{nameof(field.Name)}",
            FieldNameRequired);
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        (Variable Name, Symbol Type) field = (Variable.Unnamed, null!);

        // Act
        Action act = () => _ = (Field)field;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(field)}.{nameof(field.Type)}",
            FieldTypeRequired);
    }
}