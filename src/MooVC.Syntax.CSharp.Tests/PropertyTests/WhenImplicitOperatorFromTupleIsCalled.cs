namespace MooVC.Syntax.CSharp.PropertyTests;

using static MooVC.Syntax.CSharp.Property_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullNameThenThrows()
    {
        // Arrange
        (Name Name, Symbol Type) property = (null!, Symbol.Undefined);

        // Act
        Action act = () => _ = (Property)property;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(property)}.{nameof(property.Name)}",
            PropertyNameRequired);
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        (Name Name, Symbol Type) property = (Name.Unnamed, null!);

        // Act
        Action act = () => _ = (Property)property;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(property)}.{nameof(property.Type)}",
            PropertyTypeRequired);
    }
}