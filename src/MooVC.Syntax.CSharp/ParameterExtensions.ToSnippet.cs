namespace MooVC.Syntax.CSharp
{
    using System.Collections.Immutable;
    using System.Linq;

    /// <summary>
    /// Provides snippet conversion helpers for <see cref="Parameter"/> values.
    /// </summary>
    public static partial class ParameterExtensions
    {
        private const string Separator = ", ";

        /// <summary>
        /// Creates a snippet representation of the C# syntax element.
        /// </summary>
        /// <param name="parameters">The parameters.</param>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        internal static Snippet ToSnippet(this ImmutableArray<Parameter> parameters, Parameter.Options options)
        {
            if (parameters.IsDefaultOrEmpty)
            {
                return Snippet.Empty;
            }

            var ordered = parameters
                .OrderBy(parameter => parameter.Modifier.IsParams)
                .ThenByDescending(parameter => parameter.Default.IsEmpty)
                .ToImmutableArray();

            // Preserve the leading line break before a conditional attribute on the first parameter.
            string snippet = string.Join(Separator, ordered
                .Select(parameter => parameter.ToSnippet(options).ToString())
                .Where(parameter => !string.IsNullOrWhiteSpace(parameter)));

            return Snippet.From(options, snippet);
        }
    }
}