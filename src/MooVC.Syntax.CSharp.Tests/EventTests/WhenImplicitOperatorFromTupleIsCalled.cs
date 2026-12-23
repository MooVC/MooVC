namespace MooVC.Syntax.CSharp.EventTests;

using static MooVC.Syntax.CSharp.Event_Resources;

public sealed class WhenImplicitOperatorFromTupleIsCalled
{
    [Test]
    public async Task GivenNullHandlerThenThrows()
    {
        // Arrange
        (Name Name, Symbol Handler) @event = (Name.Unnamed, null!);

        // Act
        Action act = () => _ = (Event)@event;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"@{nameof(@event)}.{nameof(@event.Handler)}",
            EventHandlerRequired);
    }

    [Test]
    public async Task GivenNullNameThenThrows()
    {
        // Arrange
        (Name Name, Symbol Handler) @event = (null!, Symbol.Undefined);

        // Act
        Action act = () => _ = (Event)@event;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            $"@{nameof(@event)}.{nameof(@event.Name)}",
            EventNameRequired);
    }
}