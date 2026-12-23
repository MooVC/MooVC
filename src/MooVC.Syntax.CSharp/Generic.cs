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
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Generic_Resources;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a generic type-parameter declaration.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from a type-parameter name (<see cref="Name" />).
    /// Constraints and variance are configured separately from the name.
    /// </remarks>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Generic
        : IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Generic Undefined = new Generic();

        /// <summary>
        /// Gets the names on the Generic.
        /// </summary>
        /// <value>The names.</value>
        public static readonly Func<Generic, string> Names = generic => generic.Name;

        /// <summary>
        /// Initializes a new instance of the Generic class.
        /// </summary>
        internal Generic()
        {
        }

        /// <summary>
        /// Gets the name on the Generic.
        /// </summary>
        /// <value>The name.</value>
        [Descriptor("Named")]
        public Name Name { get; internal set; } = Name.Unnamed;

        /// <summary>
        /// Gets the constraints on the Generic.
        /// </summary>
        /// <value>The constraints.</value>
        public ImmutableArray<Constraint> Constraints { get; internal set; } = ImmutableArray<Constraint>.Empty;

        /// <summary>
        /// Gets a value indicating whether the Generic is undefined.
        /// </summary>
        /// <value>A value indicating whether the Generic is undefined.</value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets the variance modifier for an interface type parameter.
        /// </summary>
        /// <value>
        /// <c>in</c> for contravariance, <c>out</c> for covariance, or <see cref="Variances.None" /> for invariance.
        /// </value>
        public Variances Variance { get; internal set; } = Variances.None;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Generic" /> to <see cref="string" />.
        /// </summary>
        /// <param name="generic">The <see cref="Generic" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Generic generic)
        {
            _ = generic.MustNotBeNullForConversionTo(typeof(string));

            return generic.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Generic" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="generic">The <see cref="Generic" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Generic generic)
        {
            _ = generic.MustNotBeNullForConversionTo(typeof(Snippet));

            return Snippet.From(generic);
        }

        /// <summary>
        /// Creates a generic type parameter from its name.
        /// </summary>
        /// <param name="name">The name used to declare the type parameter.</param>
        /// <returns>A type parameter with no constraints or variance modifier.</returns>
        public static implicit operator Generic(Name name)
        {
            _ = name.MustNotBeNullForConversionTo(typeof(Generic));

            return new Generic()
                .Named(name);
        }

        /// <summary>
        /// Returns an enumerator that iterates through all symbols contained in the constraints.
        /// </summary>
        /// <remarks>
        /// The enumerator iterates over all symbols from each constraint in the order they appear.
        /// The collection should not be modified during enumeration.
        /// </remarks>
        /// <returns>An enumerator that can be used to iterate through the collection of symbols.</returns>
        public IEnumerator<Qualifier> GetEnumerator()
        {
            foreach (Qualifier qualifier in Constraints.SelectMany(constraint => constraint))
            {
                yield return qualifier;
            }
        }

        /// <summary>
        /// Returns the string representation of the Generic.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return Name;
        }

        /// <summary>
        /// Creates a snippet representation of generic constraints.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Qualification.Options options)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Generic)));

            if (Constraints.IsDefaultOrEmpty)
            {
                return Snippet.Empty;
            }

            string[] clauses = Constraints
                .Select(constraint => $"where {Name} : {constraint.ToSnippet(options)}")
                .ToArray();

            return Snippet.From(options, clauses);
        }

        /// <summary>
        /// Validates the Generic.
        /// </summary>
        /// <remarks>Required members include: Constraints, Name.</remarks>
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
                .IncludeIf(!Constraints.IsDefaultOrEmpty, nameof(Constraints), constraint => !constraint.IsUnspecified, Constraints)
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

        /// <summary>
        /// Renders the type parameter's name with its variance modifier when specified.
        /// </summary>
        /// <returns>The name to use in an interface's type parameter list.</returns>
        internal string ToVariantName()
        {
            return Variance == Variances.None ? (string)Name : $"{Variance} {Name}";
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Generic)} {{ " +
                $"{nameof(Constraints)} = `{DebuggerDisplayFormatter.Format(Constraints)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}`, " +
                $"{nameof(Variance)} = `{DebuggerDisplayFormatter.Format(Variance)}` }}";
        }
    }
}