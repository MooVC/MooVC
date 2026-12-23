namespace MooVC.Syntax.CSharp.StructTests.KindsTests;

using static MooVC.Syntax.CSharp.Struct_Resources;

public sealed class WhenPlusOperatorIsCalled
{
    [Test]
    public async Task GivenInvalidCombinationThenThrows()
    {
        // Arrange
        Struct.Kinds left = Struct.Kinds.Ref;
        Struct.Kinds right = Struct.Kinds.Record;

        // Act
        Action act = () => _ = left + right;

        // Assert
        InvalidOperationException exception = await Assert.That(act).ThrowsExactly<InvalidOperationException>().And.IsNotNull();
        _ = await Assert.That(exception.Message).IsEqualTo(KindPlusOperatorNotSupported.Format(left, right));
    }

    [Test]
    public async Task GivenNullLeftThenThrows()
    {
        // Arrange
        Struct.Kinds? left = default;
        Struct.Kinds right = Struct.Kinds.Record;

        // Act
        Action act = () => _ = left! + right;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(left),
            KindPlusOperatorLeftRequired.Format(nameof(Struct.Kinds), right));
    }

    [Test]
    public async Task GivenNullRightThenThrows()
    {
        // Arrange
        Struct.Kinds left = Struct.Kinds.Record;
        Struct.Kinds? right = default;

        // Act
        Action act = () => _ = left + right!;

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(right),
            KindPlusOperatorRightRequired.Format(nameof(Struct.Kinds), left));
    }

    [Test]
    public async Task GivenReadonlyRecordThenCombinedKindReturned()
    {
        // Arrange
        Struct.Kinds left = Struct.Kinds.ReadOnly;
        Struct.Kinds right = Struct.Kinds.Record;

        // Act
        Struct.Kinds result = left + right;

        // Assert
        _ = await Assert.That(result.ToString()).IsEqualTo("readonly record");
    }
}