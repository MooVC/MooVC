namespace MooVC.Syntax.CSharp.ParameterTests;

using static MooVC.Syntax.CSharp.Parameter_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullNameThenThrows()
    {
        // Arrange
        (Variable Name, Symbol Type) parameter = (null!, Symbol.Undefined);

        // Act
        Action act = () => _ = (Parameter)parameter;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(parameter)}.{nameof(parameter.Name)}",
            ParameterNameRequired);
    }

    [Test]
    public async Task GivenNullTypeThenThrows()
    {
        // Arrange
        (Variable Name, Symbol Type) parameter = (Variable.Unnamed, null!);

        // Act
        Action act = () => _ = (Parameter)parameter;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(parameter)}.{nameof(parameter.Type)}",
            ParameterTypeRequired);
    }
}