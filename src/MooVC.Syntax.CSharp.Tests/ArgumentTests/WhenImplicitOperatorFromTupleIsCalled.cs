namespace MooVC.Syntax.CSharp.ArgumentTests;

using static MooVC.Syntax.CSharp.Argument_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullNameThenThrows()
    {
        // Arrange
        (Name Name, Snippet Value) argument = (null!, Snippet.Empty);

        // Act
        Action act = () => _ = (Argument)argument;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(argument)}.{nameof(argument.Name)}",
            ArgumentNameRequired);
    }

    [Test]
    public async Task GivenNullValueThenThrows()
    {
        // Arrange
        (Name Name, Snippet Value) argument = (Name.Unnamed, null!);

        // Act
        Action act = () => _ = (Argument)argument;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(argument)}.{nameof(argument.Value)}",
            ArgumentValueRequired);
    }
}