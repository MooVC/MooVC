namespace MooVC
{
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using Light.GuardClauses;
    using static MooVC.StringExtensions_Resources;

    /// <summary>
    /// Provides extensions relating to <see cref="string" />.
    /// </summary>
    public static partial class StringExtensions
    {
        /// <summary>
        /// Formats a composite string using the current culture.
        /// </summary>
        /// <param name="value">A composite format string.</param>
        /// <param name="arguments">An object array that contains zero or more objects to format.</param>
        /// <returns>
        /// A copy of <paramref name="value" /> in which the format items are replaced by the string representation of each object in <paramref name="arguments" />.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string Format(this string value, params object[] arguments)
        {
            _ = value.MustNotBeNull(message: FormatValueRequired);
            _ = arguments.MustNotBeNull(message: FormatArgumentsRequired);

            return string.Format(CultureInfo.CurrentCulture, value, arguments);
        }
    }
}