namespace MooVC.Syntax.Formatting
{
    using System;

    public static partial class StringExtensions
    {
        private static ArgumentException CreateArgumentException(string value, string parameterName, string message)
        {
            if (value is null)
            {
                return new ArgumentNullException(parameterName, message);
            }

            return new ArgumentException(message, parameterName);
        }
    }
}