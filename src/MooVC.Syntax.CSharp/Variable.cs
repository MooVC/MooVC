namespace MooVC.Syntax.CSharp
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using System.Text;
    using Fluentify;
    using Light.GuardClauses;
    using Monify;
    using MooVC.Syntax.Formatting;
    using MooVC.Syntax.Validation;
    using static MooVC.Syntax.CSharp.Variable_Resources;

    /// <summary>
    /// Represents an identifier token used for names in generated C# code.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from a variable identifier (<see cref="Identifier" />) or syntax name
    /// (<see cref="Name" />). Rendering applies variable casing options rather than treating the input as arbitrary
    /// source text.
    /// </remarks>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Monify(Type = typeof(Identifier))]
    [SkipAutoInitialization]
    public sealed partial class Variable
        : IValidatableObject
    {
        /// <summary>
        /// Represents the unnamed for the Variable.
        /// </summary>
        public static readonly Variable Unnamed = Identifier.Unnamed;

        /// <summary>
        /// Initializes a new instance of the Variable class.
        /// </summary>
        /// <param name="value">The value.</param>
        internal Variable(Identifier value)
        {
            _value = value ?? Identifier.Unnamed;
        }

        /// <summary>
        /// Gets a value indicating whether the Variable is unnamed.
        /// </summary>
        /// <value>A value indicating whether the Variable is unnamed.</value>
        public bool IsUnnamed => this == Unnamed;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Variable" /> to <see cref="string" />.
        /// </summary>
        /// <param name="variable">The <see cref="Variable" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Variable variable)
        {
            _ = variable.MustNotBeNullForConversionTo(typeof(string));

            return variable.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Variable" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="variable">The <see cref="Variable" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Variable variable)
        {
            _ = variable.MustNotBeNullForConversionTo(typeof(Snippet));

            return variable.ToSnippet(Options.Camel);
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Name" /> to <see cref="Variable" />.
        /// </summary>
        /// <param name="name">The <see cref="Name" /> value to convert.</param>
        /// <returns>The converted <see cref="Variable" /> value.</returns>
        public static implicit operator Variable(Name name)
        {
            _ = name.MustNotBeNullForConversionTo(typeof(Variable));

            return name.ToString();
        }

        /// <summary>
        /// Returns the string representation of the Variable.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return ToSnippet(Options.Camel);
        }

        /// <summary>
        /// Creates a snippet representation of the C# syntax element.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Options options)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Variable)));

            string value = _value.ToSnippet(options);

            if (Aliases.IsSystem(value))
            {
                return value.ToCamelCase();
            }

            const char ReservationPrefix = '@';
            const char UnderscorePrefix = '_';

            var identifier = new StringBuilder(value);

            if (options.UseUnderscore)
            {
                identifier = identifier.Prepend(UnderscorePrefix);
            }
            else if (options.Casing != Identifier.Casing.Pascal && identifier.IsReserved())
            {
                identifier = identifier.Prepend(ReservationPrefix);
            }

            return identifier.ToString();
        }

        /// <summary>
        /// Validates the Variable.
        /// </summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            return Validate();

            IEnumerable<ValidationResult> Validate()
            {
                if (IsUnnamed || Aliases.IsSystem(_value))
                {
                    yield break;
                }

                foreach (ValidationResult result in _value.Validate(validationContext))
                {
                    yield return new ValidationResult(result.ErrorMessage, new[] { nameof(Variable) });
                }
            }
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Variable)} {{ {_value} }}";
        }
    }
}