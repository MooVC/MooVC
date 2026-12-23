namespace MooVC.Syntax.CSharp
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Qualification_Resources;
    using Ignore = Valuify.IgnoreAttribute;
    using Kind = System.Type;

    /// <summary>
    /// Represents a qualified C# symbol name.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from qualified name text, a moniker, CLR type metadata, or
    /// <c>(Moniker Name, Qualifier Qualifier)</c> tuple. Name text with a global prefix is normalized before it is
    /// split into moniker and qualifier components.
    /// </remarks>
    [AutoInitializeWith(nameof(Unnamed))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Qualification
        : IComparable<Qualification>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Qualification Unnamed = new Qualification();

        /// <summary>
        /// Initializes a new instance of the Qualification class.
        /// </summary>
        internal Qualification()
        {
        }

        /// <summary>
        /// Gets a value indicating whether the Name is undefined.
        /// </summary>
        /// <value>A value indicating whether the Name is undefined.</value>
        [Ignore]
        public bool IsUnnamed => this == Unnamed;

        /// <summary>
        /// Gets the moniker on the Name.
        /// </summary>
        /// <value>The moniker.</value>
        [Descriptor("KnownAs")]
        public Moniker Moniker { get; internal set; } = Moniker.Unnamed;

        /// <summary>
        /// Gets the qualifier on the Name.
        /// </summary>
        /// <value>The qualifier.</value>
        [Descriptor("From")]
        public Qualifier Qualifier { get; internal set; } = Qualifier.Unqualified;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Qualification" /> to <see cref="string" />.
        /// </summary>
        /// <param name="symbol">The <see cref="Qualification" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Qualification symbol)
        {
            _ = symbol.MustNotBeNullForConversionTo(typeof(string));

            return symbol.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Qualification" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="symbol">The <see cref="Qualification" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Qualification symbol)
        {
            _ = symbol.MustNotBeNullForConversionTo(typeof(Snippet));

            return Snippet.From(symbol.ToString());
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="string" /> to <see cref="Qualification" />.
        /// </summary>
        /// <param name="name">The <see cref="string" /> value to convert.</param>
        /// <returns>The converted <see cref="Qualification" /> value.</returns>
        public static implicit operator Qualification(string name)
        {
            _ = name.MustNotBeNullForConversionTo(typeof(Qualification));

            return Create(name);
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Moniker" /> to <see cref="Qualification" />.
        /// </summary>
        /// <param name="moniker">The <see cref="Moniker" /> value to convert.</param>
        /// <returns>The converted <see cref="Qualification" /> value.</returns>
        public static implicit operator Qualification(Moniker moniker)
        {
            _ = moniker.MustNotBeNullForConversionTo(typeof(Qualification));

            return new Qualification()
                .KnownAs(moniker);
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Kind" /> to <see cref="Qualification" />.
        /// </summary>
        /// <param name="type">The <see cref="Kind" /> value to convert.</param>
        /// <returns>The converted <see cref="Qualification" /> value.</returns>
        public static implicit operator Qualification(Kind type)
        {
            _ = type.MustNotBeNullForConversionTo(typeof(Qualification));

            return new Qualification()
                .From(type)
                .KnownAs(type);
        }

        /// <summary>
        /// Defines an implicit conversion to <see cref="Qualification" />.
        /// </summary>
        /// <param name="name">The value to convert.</param>
        /// <returns>The converted <see cref="Qualification" /> value.</returns>
        public static implicit operator Qualification((Moniker Name, Qualifier Qualifier) name)
        {
            _ = name.Name.MustNotBeNull(message: QualificationNameRequired);
            _ = name.Qualifier.MustNotBeNull(message: QualificationQualifierRequired);

            return new Qualification()
                .From(name.Qualifier)
                .KnownAs(name.Name);
        }

        /// <summary>
        /// Defines the less than operator for the Name.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is less than <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator <(Qualification left, Qualification right)
        {
            if (left is null)
            {
                return right is object;
            }

            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Defines the greater than operator for the Name.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is greater than <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator >(Qualification left, Qualification right)
        {
            if (left is null)
            {
                return false;
            }

            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Defines the less than or equal to operator for the Name.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is less than or equal to <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator <=(Qualification left, Qualification right)
        {
            return !(left > right);
        }

        /// <summary>
        /// Defines the greater than or equal to operator for the Name.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is greater than or equal to <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator >=(Qualification left, Qualification right)
        {
            return !(left < right);
        }

        /// <summary>
        /// Compares this Name to another instance.
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns>A signed integer indicating relative order.</returns>
        public int CompareTo(Qualification other)
        {
            return other is null
                ? 1
                : Moniker.CompareTo(other.Moniker);
        }

        /// <summary>
        /// Returns the string representation of the Name.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return ToString(Options.Default);
        }

        /// <summary>
        /// Creates a snippet representation of the C# syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Options options)
        {
            return ToString(options);
        }

        /// <summary>
        /// Validates the Name.
        /// </summary>
        /// <remarks>Required members include: Arguments, Name, Qualifier.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUnnamed)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            return validationContext
                .Include(nameof(Moniker), _ => !Moniker.IsUnnamed, Moniker)
                .And(nameof(Qualifier), Qualifier)
                .Results;
        }

        private static Qualification Create(string name)
        {
            string qualifiedName = RemoveGlobalPrefix(name);
            int separator = qualifiedName.LastIndexOf('.');

            if (separator < 0)
            {
                return new Qualification()
                    .KnownAs(qualifiedName);
            }

            string moniker = qualifiedName.Substring(separator + 1);

            string qualifier = separator == 0
                ? string.Empty
                : qualifiedName.Substring(0, separator);

            return new Qualification()
                .From(qualifier)
                .KnownAs(moniker);
        }

        private static string RemoveGlobalPrefix(string name)
        {
            const string GlobalPrefix = "global::";

            return name.StartsWith(GlobalPrefix, StringComparison.Ordinal)
                ? name.Substring(GlobalPrefix.Length)
                : name;
        }

        private string ToString(Options options)
        {
            _ = options.MustNotBeNull(message: ToStringOptionsRequired.Format(typeof(Qualification)));

            if (IsUnnamed)
            {
                return string.Empty;
            }

            string signature = Moniker;

            if (!Aliases.IsSystem(signature))
            {
                signature = GetQualifiedSignature(options, signature);
            }

            return signature;
        }

        private Snippet GetQualifiedSignature(Options options, string signature)
        {
            if (Qualifier.IsUnqualified || options.Format == Options.Formats.Minimum)
            {
                const int SuffixLength = 9;

                if (signature.Length > SuffixLength && signature.EndsWith(nameof(Attribute), StringComparison.Ordinal))
                {
                    signature = signature.Substring(0, signature.Length - SuffixLength);
                }

                return signature;
            }

            signature = $"{Qualifier}.{signature}";

            if (options.Format == Options.Formats.Global)
            {
                return $"global::{signature}";
            }

            return signature;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Qualification)} {{ " +
                $"{nameof(IsUnnamed)} = `{DebuggerDisplayFormatter.Format(IsUnnamed)}`, " +
                $"{nameof(Moniker)} = `{DebuggerDisplayFormatter.Format(Moniker)}`, " +
                $"{nameof(Qualifier)} = `{DebuggerDisplayFormatter.Format(Qualifier)}` }}";
        }
    }
}