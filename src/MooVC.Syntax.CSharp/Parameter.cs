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
    using MooVC.Syntax.Formatting;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Parameter_Resources;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a C# parameter declaration, including modifier, type, name, and default value.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from a <c>(Variable Name, Symbol Type)</c> tuple. The tuple sets the
    /// declared parameter identifier and type while attributes, modifiers, and default value remain explicit state.
    /// </remarks>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Parameter
        : IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined parameter instance used as a placeholder.
        /// </summary>
        public static readonly Parameter Undefined = new Parameter();

        /// <summary>
        /// Initializes a new instance of the Parameter class.
        /// </summary>
        internal Parameter()
        {
        }

        /// <summary>
        /// Gets the attribute list applied to the parameter.
        /// </summary>
        /// <value>The attributes emitted before the parameter declaration.</value>
        [Descriptor("AttributedWith")]
        public ImmutableArray<Attribute> Attributes { get; internal set; } = ImmutableArray<Attribute>.Empty;

        /// <summary>
        /// Gets the default value snippet for optional parameters.
        /// </summary>
        /// <value>The default value expression snippet.</value>
        [Descriptor("DefaultedTo")]
        public Snippet Default { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets a value indicating whether this parameter is the undefined sentinel.
        /// </summary>
        /// <value>A value indicating whether this instance is the undefined sentinel.</value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets the parameter modifier (in, ref, out, params, scoped, this).
        /// </summary>
        /// <value>The parameter modifier that affects passing semantics.</value>
        public Modes Modifier { get; internal set; } = Modes.None;

        /// <summary>
        /// Gets the parameter name.
        /// </summary>
        /// <value>The parameter identifier.</value>
        [Descriptor("Named")]
        public Variable Name { get; internal set; } = Variable.Unnamed;

        /// <summary>
        /// Gets the parameter type symbol.
        /// </summary>
        /// <value>The parameter type symbol.</value>
        [Descriptor("OfType")]
        public Symbol Type { get; internal set; } = Symbol.Undefined;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Parameter" /> to <see cref="string" />.
        /// </summary>
        /// <param name="parameter">The <see cref="Parameter" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Parameter parameter)
        {
            _ = parameter.MustNotBeNullForConversionTo(typeof(string));

            return parameter.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Parameter" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="parameter">The <see cref="Parameter" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Parameter parameter)
        {
            _ = parameter.MustNotBeNullForConversionTo(typeof(Snippet));

            return Snippet.From(parameter.ToString());
        }

        /// <summary>
        /// Defines an implicit conversion to <see cref="Parameter" />.
        /// </summary>
        /// <param name="parameter">The value to convert.</param>
        /// <returns>The converted <see cref="Parameter" /> value.</returns>
        public static implicit operator Parameter((Variable Name, Symbol Type) parameter)
        {
            _ = parameter.Name.MustNotBeNull(message: ParameterNameRequired);
            _ = parameter.Type.MustNotBeNull(message: ParameterTypeRequired);

            return new Parameter()
                .Named(parameter.Name)
                .OfType(parameter.Type);
        }

        /// <summary>
        /// Returns an enumerator that iterates through all symbols contained in the attributes collection, followed by
        /// the type symbol.
        /// </summary>
        /// <remarks>The enumerator yields all symbols from each attribute in the order they appear, and
        /// then yields the type symbol as the final element. The returned enumerator reflects the state of the
        /// collection at the time of enumeration.</remarks>
        /// <returns>An enumerator that can be used to iterate through the collection of symbols, including all attribute symbols
        /// and the type symbol.</returns>
        public IEnumerator<Qualifier> GetEnumerator()
        {
            foreach (Qualifier qualifier in Attributes
                .SelectMany(attribute => attribute)
                .Concat(Type))
            {
                yield return qualifier;
            }
        }

        /// <summary>
        /// Returns the C# source representation of the parameter declaration.
        /// </summary>
        /// <returns>The rendered parameter text.</returns>
        public override string ToString()
        {
            return ToSnippet(Options.Camel);
        }

        /// <summary>
        /// Creates a snippet representation of the parameter declaration.
        /// </summary>
        /// <param name="options">The formatting options for the parameter.</param>
        /// <returns>The parameter declaration snippet.</returns>
        public Snippet ToSnippet(Options options)
        {
            _ = options.MustNotBeNull(message: ToStringOptionsRequired.Format(typeof(Parameter)));

            if (IsUndefined)
            {
                return Snippet.Empty;
            }

            return ToSnippet(options, Snippet.Empty, string.Empty);
        }

        /// <summary>
        /// Validates the parameter declaration before rendering.
        /// </summary>
        /// <remarks>
        /// Ensures the parameter has a name and type, attributes are valid, and the default value is a single-line expression.
        /// </remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefined)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            IEnumerable<ValidationResult> results = Enumerable.Empty<ValidationResult>();

            if (Default.IsMultiLine)
            {
                results = results.Append(new ValidationResult(
                    ValidateDefaultInvalid.Format(nameof(Default), nameof(Parameter), nameof(Type), Type, nameof(Name), Name),
                    new[] { nameof(Default) }));
            }

            return validationContext
                .IncludeIf(!Attributes.IsDefaultOrEmpty, nameof(Attributes), attribute => !attribute.IsUnspecified, results, Attributes)
                .And(nameof(Name), _ => !Name.IsUnnamed, Name)
                .And(nameof(Type), _ => !Type.IsUndefined, Type)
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

        /// <summary>
        /// Renders a parameter, filling in a missing type or name from the enclosing declaration.
        /// </summary>
        /// <param name="options">The formatting options for the parameter.</param>
        /// <param name="fallbackType">The type syntax to use when the parameter type is undefined.</param>
        /// <param name="fallbackName">The name to use when the parameter is unnamed.</param>
        /// <returns>The parameter declaration, including any attributes, modifier, and default value.</returns>
        internal Snippet ToSnippet(Options options, Snippet fallbackType, string fallbackName)
        {
            const string separator = " ";

            var attributes = Attributes.ToSnippet(options);
            string @default = GetDefault();
            string modifier = Modifier;
            string name = Name.IsUnnamed ? fallbackName : Name.ToSnippet(options).ToString();
            Snippet type = Type.IsUndefined ? fallbackType : Type.ToSnippet(options);

            if (attributes.IsMultiLine)
            {
                string declaration = separator.Combine(modifier, type, name, @default);

                return Snippet.Blank.Append(options, attributes, Snippet.From(options, declaration));
            }

            return separator.Combine(attributes, modifier, type, name, @default);
        }

        private string GetDefault()
        {
            return Default.IsSingleLine
                ? $"= {Default}"
                : string.Empty;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Parameter)} {{ " +
                $"{nameof(Attributes)} = `{DebuggerDisplayFormatter.Format(Attributes)}`, " +
                $"{nameof(Default)} = `{DebuggerDisplayFormatter.Format(Default)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Modifier)} = `{DebuggerDisplayFormatter.Format(Modifier)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}`, " +
                $"{nameof(Type)} = `{DebuggerDisplayFormatter.Format(Type)}` }}";
        }
    }
}