namespace MooVC.Syntax.CSharp
{
    using System;
    using System.Collections.Immutable;
    using System.Linq;
    using MooVC.Syntax.Formatting;

    /// <summary>
    /// Provides snippet conversion helpers for <see cref="Generic"/> values.
    /// </summary>
    public static partial class GenericExtensions
    {
        private const string Separator = ", ";

        /// <summary>
        /// Renders a separate <c>where</c> clause for each constrained type parameter.
        /// </summary>
        /// <param name="generics">The type parameters in declaration order.</param>
        /// <param name="options">The options.</param>
        /// <returns>The constraint clauses, or an empty snippet if there are none.</returns>
        internal static Snippet ToSnippet(this ImmutableArray<Generic> generics, Qualification.Options options)
        {
            if (generics.IsDefaultOrEmpty)
            {
                return Snippet.Empty;
            }

            Snippet[] clauses = generics
                .Select(parameter => parameter.ToSnippet(options))
                .ToArray();

            return Snippet.Empty.Combine(options, clauses);
        }

        /// <summary>
        /// Renders a comma-separated list of type parameter names.
        /// </summary>
        /// <param name="generics">The generics.</param>
        /// <param name="formatter">The formatter.</param>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        internal static Snippet ToSnippet(this ImmutableArray<Generic> generics, Func<Generic, string> formatter, Snippet.Options options)
        {
            if (generics.IsDefaultOrEmpty)
            {
                return Snippet.Empty;
            }

            string snippet = Separator.Combine(generics, formatter);

            return Snippet.From(options, snippet);
        }
    }
}