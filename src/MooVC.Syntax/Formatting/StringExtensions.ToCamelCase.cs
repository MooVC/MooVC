namespace MooVC.Syntax.Formatting
{
    using System.Globalization;
    using Light.GuardClauses;
    using static MooVC.Syntax.Formatting.StringExtensions_Resources;

    public static partial class StringExtensions
    {
        /// <summary>
        /// Performs the to camel case operation for the formatting helper.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The string.</returns>
        public static string ToCamelCase(this string value)
        {
            _ = value.MustNotBeNullOrWhiteSpace(input => CreateArgumentException(input, nameof(value), ToCamelCaseValueRequired));

            return ToCased(value, character => char.ToLower(character, CultureInfo.InvariantCulture));
        }
    }
}