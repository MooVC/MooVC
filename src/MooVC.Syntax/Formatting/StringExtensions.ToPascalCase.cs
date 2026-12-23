namespace MooVC.Syntax.Formatting
{
    using System.Globalization;
    using Light.GuardClauses;
    using static MooVC.Syntax.Formatting.StringExtensions_Resources;

    public static partial class StringExtensions
    {
        /// <summary>
        /// Performs the to pascal case operation for the formatting helper.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The string.</returns>
        public static string ToPascalCase(this string value)
        {
            _ = value.MustNotBeNullOrWhiteSpace(input => CreateArgumentException(input, nameof(value), ToPascalCaseValueRequired));

            return ToCased(value, character => char.ToUpper(character, CultureInfo.InvariantCulture));
        }
    }
}