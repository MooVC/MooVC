namespace MooVC.Syntax.CSharp.QualificationTests;

using static MooVC.Syntax.CSharp.Qualification_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullNameThenThrows()
    {
        // Arrange
        (Moniker Name, Qualifier Qualifier) name = (null!, Qualifier.Unqualified);

        // Act
        Action act = () => _ = (Qualification)name;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(name)}.{nameof(name.Name)}",
            QualificationNameRequired);
    }

    [Test]
    public async Task GivenNullQualifierThenThrows()
    {
        // Arrange
        (Moniker Name, Qualifier Qualifier) name = (Moniker.Unnamed, null!);

        // Act
        Action act = () => _ = (Qualification)name;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"{nameof(name)}.{nameof(name.Qualifier)}",
            QualificationQualifierRequired);
    }
}