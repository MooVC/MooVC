namespace MooVC.Syntax.Formatting
{
    using Light.GuardClauses;
    using static MooVC.Syntax.Formatting.StringExtensions_Resources;

    public static partial class StringExtensions
    {
        /// <summary>
        /// Performs the to snake case operation for the formatting helper.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The string.</returns>
        public static string ToSnakeCase(this string value)
        {
            _ = value.MustNotBeNullOrWhiteSpace(input => CreateArgumentException(input, nameof(value), ToSnakeCaseValueRequired));

            return ToSeparatedCase(value, Underscore);
        }
    }
}