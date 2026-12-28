namespace MooVC.Syntax.CSharp
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using System.Text;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Linq;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Attribute_Resources;
    using CAttribute = System.Attribute;
    using CType = System.Type;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a C# attribute usage that can be attached to declarations.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from CLR attribute metadata (<see cref="CType" />) or a symbol reference.
    /// CLR metadata must identify an attribute type, and either path stores the attribute as a C# symbol name.
    /// </remarks>
    [AutoInitializeWith(nameof(Unspecified))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Attribute
        : IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the unspecified instance.
        /// </summary>
        public static readonly Attribute Unspecified = new Attribute();

        private static readonly string _separator = ", ";

        /// <summary>
        /// Initializes a new instance of the Attribute class.
        /// </summary>
        internal Attribute()
        {
        }

        /// <summary>
        /// Gets the arguments on the Attribute.
        /// </summary>
        /// <value>The arguments.</value>
        public ImmutableArray<Argument> Arguments { get; internal set; } = ImmutableArray<Argument>.Empty;

        /// <summary>
        /// Gets the optional preprocessor condition for this attribute in a declaration.
        /// </summary>
        /// <value>A single-line expression without <c>#if</c>, or an empty snippet for an unconditional attribute.</value>
        public Snippet Condition { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets a value indicating whether the Attribute is unspecified.
        /// </summary>
        /// <value>A value indicating whether the Attribute is unspecified.</value>
        [Ignore]
        public bool IsUnspecified => this == Unspecified;

        /// <summary>
        /// Gets the name on the Attribute.
        /// </summary>
        /// <value>The name.</value>
        [Descriptor("Named")]
        public Symbol Name { get; internal set; } = Symbol.Undefined;

        /// <summary>
        /// Gets the target on the Attribute.
        /// </summary>
        /// <value>The target.</value>
        public Specifiers Target { get; internal set; } = Specifiers.None;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Attribute" /> to <see cref="string" />.
        /// </summary>
        /// <param name="attribute">The <see cref="Attribute" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Attribute attribute)
        {
            _ = attribute.MustNotBeNullForConversionTo(typeof(string));

            return attribute.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Attribute" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="attribute">The <see cref="Attribute" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Attribute attribute)
        {
            _ = attribute.MustNotBeNullForConversionTo(typeof(Snippet));

            return attribute.ToSnippet(Options.Separate);
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="CType" /> to <see cref="Attribute" />.
        /// </summary>
        /// <param name="type">The <see cref="CType" /> value to convert.</param>
        /// <returns>The converted <see cref="Attribute" /> value.</returns>
        public static implicit operator Attribute(CType type)
        {
            _ = type.MustNotBeNullForConversionTo(typeof(Attribute));

            _ = type.MustBeAssignableTo(typeof(CAttribute), message: AttributeTypeInvalid.Format(type));

            return new Attribute()
                .Named(type);
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Symbol" /> to <see cref="Attribute" />.
        /// </summary>
        /// <param name="name">The <see cref="Symbol" /> value to convert.</param>
        /// <returns>The converted <see cref="Attribute" /> value.</returns>
        public static implicit operator Attribute(Symbol name)
        {
            _ = name.MustNotBeNullForConversionTo(typeof(Attribute));

            return new Attribute()
                .Named(name);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection of symbols.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection of symbols.</returns>
        public IEnumerator<Qualifier> GetEnumerator()
        {
            return Name.GetEnumerator();
        }

        /// <summary>
        /// Returns the string representation of the Attribute.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return ToSnippet(Options.Separate);
        }

        /// <summary>
        /// Creates a snippet representation of the C# member syntax.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Options options)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Attribute)));

            if (Name.IsUndefined)
            {
                return Snippet.Empty;
            }

            var value = new StringBuilder();

            if (Target != Specifiers.None)
            {
                string target = Target;

                value = value
                    .Append(target)
                    .Append(':');
            }

            string name = GetName(options);

            value = value.Append(name);

            if (!Arguments.IsDefaultOrEmpty)
            {
                value = AppendArguments(options, value);
            }

            return Snippet.From(options, value.ToString());
        }

        /// <summary>
        /// Validates the Attribute.
        /// </summary>
        /// <remarks>Required members include: Arguments, Name.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUnspecified)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            return validationContext
                .IncludeIf(!Arguments.IsDefaultOrEmpty, nameof(Arguments), argument => !argument.IsUndefined, Arguments)
                .AndIf(!Condition.IsEmpty, nameof(Condition), condition => condition.IsSingleLine && !string.IsNullOrWhiteSpace(condition), Condition)
                .And(nameof(Name), _ => !Name.IsUndefined, Name)
                .Results;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>An <see cref="IEnumerator"/> object that can be used to iterate through the collection.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private StringBuilder AppendArguments(Snippet.Options options, StringBuilder value)
        {
            Argument.Options declaration = Argument.Options.Declaration.WithSnippets(options);

            string[] arguments = Arguments
                .Select(argument => argument
                    .ToSnippet(declaration)
                    .ToString())
                .ToArray();

            string content = string.Join(_separator, arguments);
            string snippet = Snippet.From(options, content);

            return value.Append('(').Append(snippet).Append(')');
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Attribute)} {{ " +
                $"{nameof(Arguments)} = `{DebuggerDisplayFormatter.Format(Arguments)}`, " +
                $"{nameof(Condition)} = `{DebuggerDisplayFormatter.Format(Condition)}`, " +
                $"{nameof(IsUnspecified)} = `{DebuggerDisplayFormatter.Format(IsUnspecified)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}`, " +
                $"{nameof(Target)} = `{DebuggerDisplayFormatter.Format(Target)}` }}";
        }

        private string GetName(Qualification.Options options)
        {
            const string Suffix = nameof(Attribute);
            Symbol symbol = Name;
            Qualification name = symbol.Name;
            string moniker = name.Moniker;

            if ((name.Qualifier.IsUnqualified || options.Format.IsMinimum)
                && moniker.Length > Suffix.Length
                && moniker.EndsWith(Suffix, StringComparison.Ordinal))
            {
                string shortened = moniker.Substring(0, moniker.Length - Suffix.Length);
                symbol = symbol.Named(name.KnownAs(shortened));
            }

            return symbol.ToSnippet(options);
        }
    }
}