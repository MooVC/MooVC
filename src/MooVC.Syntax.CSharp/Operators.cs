namespace MooVC.Syntax.CSharp
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Operators_Resources;

    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents the operator section of a type declaration.
    /// </summary>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Operators
        : IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Operators Undefined = new Operators();

        /// <summary>
        /// Initializes a new instance of the Operators class.
        /// </summary>
        internal Operators()
        {
        }

        /// <summary>
        /// Gets the binaries on the Operators.
        /// </summary>
        /// <value>The binaries.</value>
        public ImmutableArray<Binary> Binaries { get; internal set; } = ImmutableArray<Binary>.Empty;

        /// <summary>
        /// Gets the comparisons on the Operators.
        /// </summary>
        /// <value>The comparisons.</value>
        public ImmutableArray<Comparison> Comparisons { get; internal set; } = ImmutableArray<Comparison>.Empty;

        /// <summary>
        /// Gets the conversions on the Operators.
        /// </summary>
        /// <value>The conversions.</value>
        public ImmutableArray<Conversion> Conversions { get; internal set; } = ImmutableArray<Conversion>.Empty;

        /// <summary>
        /// Gets a value indicating whether the Operators is undefined.
        /// </summary>
        /// <value>A value indicating whether the Operators is undefined.</value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets the unary operators declared by the containing type.
        /// </summary>
        /// <value>The unary operator declarations, or an empty array if none are defined.</value>
        public ImmutableArray<Unary> Unaries { get; internal set; } = ImmutableArray<Unary>.Empty;

        /// <summary>
        /// Returns an enumerator that iterates through all symbols contained in rendered operators.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the symbols in the collection.</returns>
        public IEnumerator<Qualifier> GetEnumerator()
        {
            foreach (Qualifier qualifier in Binaries
                .SelectMany(binary => binary.Left.Concat(binary.Result).Concat(binary.Right))
                .Concat(Comparisons.SelectMany(comparison => comparison.Subject))
                .Concat(Conversions.SelectMany(conversion => conversion))
                .Concat(Unaries.SelectMany(unary => unary.Operand.Concat(unary.Result))))
            {
                yield return qualifier;
            }
        }

        /// <summary>
        /// Returns the string representation of the Operators.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return ToSnippet(Type.Options.Default, Class.Undefined);
        }

        /// <summary>
        /// Creates a snippet representation of the C# operator syntax.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="type">The type.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Type.Options options, Type type)
        {
            _ = options.MustNotBeNull(message: ToStringOptionsRequired.Format(typeof(Operators)));
            _ = type.MustNotBeNull(message: ToStringTypeRequired.Format(nameof(Type), nameof(Operators)));

            if (IsUndefined)
            {
                return Snippet.Empty;
            }

            var binaries = Binaries.ToSnippet(options, type);
            var comparisons = Comparisons.ToSnippet(options, type);
            var conversions = Conversions.ToSnippet(options, type);
            var unaries = Unaries.ToSnippet(options, type);

            return Snippet.Blank.Combine(options, binaries, comparisons, conversions, unaries);
        }

        /// <summary>
        /// Validates the Operators.
        /// </summary>
        /// <remarks>Required members include: Binaries, Comparisons, Conversions, Unaries.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefined)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            return validationContext
                .IncludeIf(!Binaries.IsDefaultOrEmpty, nameof(Binaries), Binaries)
                .AndIf(!Comparisons.IsDefaultOrEmpty, nameof(Comparisons), Comparisons)
                .AndIf(!Conversions.IsDefaultOrEmpty, nameof(Conversions), Conversions)
                .AndIf(!Unaries.IsDefaultOrEmpty, nameof(Unaries), Unaries)
                .Results;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Operators)} {{ " +
                $"{nameof(Binaries)} = `{DebuggerDisplayFormatter.Format(Binaries)}`, " +
                $"{nameof(Comparisons)} = `{DebuggerDisplayFormatter.Format(Comparisons)}`, " +
                $"{nameof(Conversions)} = `{DebuggerDisplayFormatter.Format(Conversions)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Unaries)} = `{DebuggerDisplayFormatter.Format(Unaries)}` }}";
        }
    }
}