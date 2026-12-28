namespace MooVC.Syntax.CSharp
{
    using System.Collections.Immutable;
    using MooVC.Syntax.Formatting;

    /// <summary>
    /// Provides snippet conversion helpers for <see cref="Constraint"/> values.
    /// </summary>
    public static partial class ConstraintExtensions
    {
        private const string Separator = ", ";

        /// <summary>
        /// Renders the comma-separated constraints for one type parameter.
        /// </summary>
        /// <param name="constraints">The constraints.</param>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        internal static Snippet ToSnippet(this ImmutableArray<Constraint> constraints, Qualification.Options options)
        {
            string snippet = Separator.Combine(constraints, constraint => constraint.ToSnippet(options));

            return Snippet.From(options, snippet);
        }
    }
}