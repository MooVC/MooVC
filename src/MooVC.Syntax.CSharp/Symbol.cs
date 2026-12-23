namespace MooVC.Syntax.CSharp
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax.Formatting;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Symbol_Resources;
    using CType = System.Type;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a symbol reference, including qualification and generic arguments.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from CLR type metadata, a qualification, or
    /// <c>(Moniker Name, Qualifier Qualifier)</c> tuple. CLR metadata supplies the qualified name, constructed
    /// generic arguments, and array and nullable modifiers. Tuple input supplies only the name and qualifier.
    /// </remarks>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Symbol
        : IComparable<Symbol>,
          IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Symbol Undefined = new Symbol();
        private const string Separator = ", ";

        /// <summary>
        /// Initializes a new instance of the <see cref="Symbol" /> class with no name or type arguments.
        /// </summary>
        internal Symbol()
        {
        }

        /// <summary>
        /// Gets the arguments on the Symbol.
        /// </summary>
        /// <value>The arguments.</value>
        public ImmutableArray<Symbol> Arguments { get; internal set; } = ImmutableArray<Symbol>.Empty;

        /// <summary>
        /// Gets a value indicating whether the Symbol is undefined.
        /// </summary>
        /// <value>A value indicating whether the Symbol is undefined.</value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets a value indicating whether the Symbol is an array.
        /// </summary>
        /// <value>A value indicating whether the Symbol is an array.</value>
        public bool IsArray { get; internal set; }

        /// <summary>
        /// Gets a value indicating whether the Symbol is nullable.
        /// </summary>
        /// <value>A value indicating whether the Symbol is nullable.</value>
        public bool IsNullable { get; internal set; }

        /// <summary>
        /// Gets the name on the Symbol.
        /// </summary>
        /// <value>The name.</value>
        [Descriptor("Named")]
        public Qualification Name { get; internal set; } = Qualification.Unnamed;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Symbol" /> to <see cref="string" />.
        /// </summary>
        /// <param name="symbol">The <see cref="Symbol" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Symbol symbol)
        {
            _ = symbol.MustNotBeNullForConversionTo(typeof(string));

            return symbol.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Symbol" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="symbol">The <see cref="Symbol" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Symbol symbol)
        {
            _ = symbol.MustNotBeNullForConversionTo(typeof(Snippet));

            return Snippet.From(symbol.ToString());
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="CType" /> to <see cref="Symbol" />.
        /// </summary>
        /// <param name="type">The <see cref="CType" /> value to convert.</param>
        /// <returns>The converted <see cref="Symbol" /> value.</returns>
        public static implicit operator Symbol(CType type)
        {
            _ = type.MustNotBeNullForConversionTo(typeof(Symbol));

            CType underlying = Nullable.GetUnderlyingType(type);
            CType element = underlying ?? (type.IsArray ? type.GetElementType() : type);

            var symbol = new Symbol()
                .IsArray(type.IsArray)
                .IsNullable(underlying is object)
                .Named(element);

            return element.IsConstructedGenericType
                ? symbol.WithArguments(element.GetGenericArguments().Select(argument => (Symbol)argument).ToArray())
                : symbol;
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Qualification" /> to <see cref="Symbol" />.
        /// </summary>
        /// <param name="name">The <see cref="Qualification" /> value to convert.</param>
        /// <returns>The converted <see cref="Symbol" /> value.</returns>
        public static implicit operator Symbol(Qualification name)
        {
            _ = name.MustNotBeNullForConversionTo(typeof(Symbol));

            return new Symbol()
                .Named(name);
        }

        /// <summary>
        /// Defines an implicit conversion to <see cref="Symbol" />.
        /// </summary>
        /// <param name="name">The value to convert.</param>
        /// <returns>The converted <see cref="Symbol" /> value.</returns>
        public static implicit operator Symbol((Moniker Name, Qualifier Qualifier) name)
        {
            return (Qualification)name;
        }

        /// <summary>
        /// Defines the less than operator for the Symbol.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is less than <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator <(Symbol left, Symbol right)
        {
            if (left is null)
            {
                return right is object;
            }

            return left.CompareTo(right) < 0;
        }

        /// <summary>
        /// Defines the greater than operator for the Symbol.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is greater than <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator >(Symbol left, Symbol right)
        {
            if (left is null)
            {
                return false;
            }

            return left.CompareTo(right) > 0;
        }

        /// <summary>
        /// Defines the less than or equal to operator for the Symbol.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is less than or equal to <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator <=(Symbol left, Symbol right)
        {
            return !(left > right);
        }

        /// <summary>
        /// Defines the greater than or equal to operator for the Symbol.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>
        /// <see langword="true" /> when <paramref name="left" /> is greater than or equal to <paramref name="right" />;
        /// otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator >=(Symbol left, Symbol right)
        {
            return !(left < right);
        }

        /// <summary>
        /// Compares this Symbol to another instance.
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns>A signed integer indicating relative order.</returns>
        public int CompareTo(Symbol other)
        {
            return other is null
                ? 1
                : Name.CompareTo(other.Name);
        }

        /// <summary>
        /// Returns an enumerator that iterates through all symbols contained in the arguments.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection of symbols.</returns>
        public IEnumerator<Qualifier> GetEnumerator()
        {
            foreach (Qualifier qualifier in Arguments.SelectMany(argument => argument))
            {
                yield return qualifier;
            }

            if (!Name.Qualifier.IsUnqualified)
            {
                yield return Name.Qualifier;
            }
        }

        /// <summary>
        /// Returns the string representation of the Symbol.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return ToString(Qualification.Options.Default);
        }

        /// <summary>
        /// Creates a snippet representation of the C# syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Qualification.Options options)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Symbol)));

            return Snippet.From(options, ToString(options));
        }

        /// <summary>
        /// Validates the Symbol.
        /// </summary>
        /// <remarks>Required members include: Arguments, Name, Qualifier.</remarks>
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
                .IncludeIf(!Arguments.IsDefaultOrEmpty, nameof(Arguments), argument => !argument.IsUndefined, Arguments)
                .And(nameof(Name), _ => !Name.IsUnnamed, Name)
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

        private string ToString(Qualification.Options options)
        {
            if (IsUndefined)
            {
                return string.Empty;
            }

            string signature = Name.ToSnippet(options);

            if (!Arguments.IsDefaultOrEmpty)
            {
                string arguments = GetArgumentDeclarations(options);

                signature = $"{signature}<{arguments}>";
            }

            if (IsArray)
            {
                signature = $"{signature}[]";
            }

            if (IsNullable)
            {
                return $"{signature}?";
            }

            return signature;
        }

        private string GetArgumentDeclarations(Qualification.Options options)
        {
            string[] arguments = Arguments
                .Select(argument => (string)argument.ToSnippet(options))
                .ToArray();

            return Separator.Combine(arguments);
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Symbol)} {{ " +
                $"{nameof(Arguments)} = `{DebuggerDisplayFormatter.Format(Arguments)}`, " +
                $"{nameof(IsArray)} = `{DebuggerDisplayFormatter.Format(IsArray)}`, " +
                $"{nameof(IsNullable)} = `{DebuggerDisplayFormatter.Format(IsNullable)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}` }}";
        }
    }
}