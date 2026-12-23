namespace MooVC;

using System.ComponentModel;
using System.Globalization;

internal static class GuardAssert
{
    internal static async Task Throws<TException>(Action act, string parameterName, string expectedMessage)
        where TException : ArgumentException
    {
        TException exception = await Assert.That(act).ThrowsExactly<TException>().And.IsNotNull();

        await CheckArgument(exception, parameterName, expectedMessage);
    }

    internal static async Task Throws<TException>(Func<Task> act, string parameterName, string expectedMessage)
        where TException : ArgumentException
    {
        TException exception = await Assert.That(act).ThrowsExactly<TException>().And.IsNotNull();

        await CheckArgument(exception, parameterName, expectedMessage);
    }

    internal static async Task ThrowsCancellation(Func<Task> act, CancellationToken cancellationToken)
    {
        OperationCanceledException exception = await Assert.That(act).ThrowsExactly<OperationCanceledException>().And.IsNotNull();

        _ = await Assert.That(exception.CancellationToken).IsEqualTo(cancellationToken);
        _ = await Assert.That(exception.Message).IsEqualTo(new OperationCanceledException(cancellationToken).Message);
    }

    internal static async Task ThrowsInvalidEnum<TEnum>(Action act, string parameterName, TEnum value)
        where TEnum : struct, Enum
    {
        int invalidValue = Convert.ToInt32(value, CultureInfo.InvariantCulture);
        var expected = new InvalidEnumArgumentException(parameterName, invalidValue, typeof(TEnum));
        InvalidEnumArgumentException exception = await Assert.That(act).ThrowsExactly<InvalidEnumArgumentException>().And.IsNotNull();

        _ = await Assert.That(exception.ParamName).IsEqualTo(parameterName);
        _ = await Assert.That(exception.Message).IsEqualTo(expected.Message);
    }

    private static async Task CheckArgument(ArgumentException exception, string parameterName, string expectedMessage)
    {
        // Let .NET append the localized parameter name just as it does for the thrown exception.
        var expected = new ArgumentException(expectedMessage, parameterName);

        _ = await Assert.That(exception.ParamName).IsEqualTo(parameterName);
        _ = await Assert.That(exception.Message).IsEqualTo(expected.Message);
    }
}