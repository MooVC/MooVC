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
    using static MooVC.Syntax.CSharp.Constructor_Resources;
    using static MooVC.Syntax.Snippet.Options.Blocks;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a constructor declaration model.
    /// </summary>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Constructor
        : IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Constructor Undefined = new Constructor();

        /// <summary>
        /// Initializes a new instance of the Constructor class.
        /// </summary>
        internal Constructor()
        {
        }

        /// <summary>
        /// Gets the attributes applied to the constructor.
        /// </summary>
        /// <value>The attributes.</value>
        [Descriptor("AttributedWith")]
        public ImmutableArray<Attribute> Attributes { get; internal set; } = ImmutableArray<Attribute>.Empty;

        /// <summary>
        /// Gets the arguments passed to the constructor selected by <see cref="Initializer"/>.
        /// </summary>
        /// <value>The arguments.</value>
        public ImmutableArray<Snippet> Arguments { get; internal set; } = ImmutableArray<Snippet>.Empty;

        /// <summary>
        /// Gets the body on the Constructor.
        /// </summary>
        /// <value>The body.</value>
        public Snippet Body { get; internal set; } = Snippet.Empty;

        /// <summary>
        /// Gets the extensibility on the Constructor.
        /// </summary>
        /// <value>The extensibility.</value>
        public Modifiers Extensibility { get; internal set; } = Modifiers.Implicit;

        /// <summary>
        /// Gets the constructor initializer to render before the body.
        /// </summary>
        /// <value>The initializer, defaulting to <see cref="Initializers.Automatic"/>.</value>
        public Initializers Initializer { get; internal set; } = Initializers.Automatic;

        /// <summary>
        /// Gets a value indicating whether the Constructor is undefined.
        /// </summary>
        /// <value>A value indicating whether the Constructor is undefined.</value>
        [Ignore]
        public bool IsUndefined => this == Undefined;

        /// <summary>
        /// Gets the parameters on the Constructor.
        /// </summary>
        /// <value>The parameters.</value>
        public ImmutableArray<Parameter> Parameters { get; internal set; } = ImmutableArray<Parameter>.Empty;

        /// <summary>
        /// Gets the scope on the Constructor.
        /// </summary>
        /// <value>The scope.</value>
        public Scopes Scope { get; internal set; } = Scopes.Public;

        /// <summary>
        /// Gets the warning identifiers to disable for this constructor, including its attributes and initializer.
        /// </summary>
        /// <value>Warning identifiers to restore immediately after the declaration.</value>
        [Descriptor("SuppressWarnings")]
        public ImmutableArray<Snippet> SuppressedWarnings { get; internal set; } = ImmutableArray<Snippet>.Empty;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Constructor" /> to <see cref="string" />.
        /// </summary>
        /// <param name="constructor">The <see cref="Constructor" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Constructor constructor)
        {
            _ = constructor.MustNotBeNullForConversionTo(typeof(string));

            return constructor.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Constructor" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="constructor">The <see cref="Constructor" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Constructor constructor)
        {
            _ = constructor.MustNotBeNullForConversionTo(typeof(Snippet));

            return Snippet.From(constructor);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection of symbols.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection of symbols.</returns>
        public IEnumerator<Qualifier> GetEnumerator()
        {
            foreach (Qualifier qualifier in Attributes
                .SelectMany(attribute => attribute)
                .Concat(Parameters.SelectMany(parameter => parameter)))
            {
                yield return qualifier;
            }
        }

        /// <summary>
        /// Returns the string representation of the Constructor.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return ToSnippet(Name.Unnamed, Type.Options.Default);
        }

        /// <summary>
        /// Creates a snippet representation of the C# member syntax.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="type">The type.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Type.Options options, Type type)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Constructor)));
            _ = type.MustNotBeNull(message: ToStringTypeRequired.Format(nameof(Type), nameof(Constructor)));

            return ToSnippet(type.Declaration.Name, options, isUnion: type is Union);
        }

        /// <summary>
        /// Validates the Constructor.
        /// </summary>
        /// <remarks>Required members include: Parameters.</remarks>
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
                .IncludeIf(!Parameters.IsDefaultOrEmpty, nameof(Parameters), parameter => !parameter.IsUndefined, Parameters)
                .AndIf(!Attributes.IsDefaultOrEmpty, nameof(Attributes), attribute => !attribute.IsUnspecified, Attributes)
                .AndIf(!SuppressedWarnings.IsDefaultOrEmpty, nameof(SuppressedWarnings), warning => warning.IsSingleLine && !string.IsNullOrWhiteSpace(warning), SuppressedWarnings)
                .Results;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        internal Initializers ResolveInitializer(bool isUnion)
        {
            if (!Initializer.IsAutomatic)
            {
                return Initializer;
            }

            if (Arguments.IsDefaultOrEmpty)
            {
                return Initializers.None;
            }

            return isUnion ? Initializers.This : Initializers.Base;
        }

        private Snippet GetSignature(Name name, Type.Options options)
        {
            const string Separator = " ";

            var attributes = Attributes.ToSnippet(options);
            string extensibility = Extensibility;
            Parameter.Options parameterOptions = Parameter.Options.Camel.WithQualifications(options.Qualifications);
            var parameters = Parameters.ToSnippet(parameterOptions);
            string scope = Scope;
            string signature = Separator.Combine(scope, extensibility, $"{name}({parameters})");

            return Snippet
                .From(options, signature)
                .Prepend(options, attributes);
        }

        private string ToSnippet(Name name, Type.Options options, bool isUnion = false)
        {
            if (IsUndefined)
            {
                return Snippet.Empty;
            }

            Snippet signature = GetSignature(name, options);
            Snippet.Options snippets = FormatBlockStyle(options);
            Initializers initializer = ResolveInitializer(isUnion);

            if (!initializer.IsNone)
            {
                const string Separator = ", ";

                string arguments = Separator.Combine(Arguments, argument => argument);
                signature = signature.Append(options, $"{snippets.Whitespace}: {initializer}({arguments})");
            }

            Snippet declaration = Body.Block(snippets, signature);

            string warnings = ", ".Combine(SuppressedWarnings, warning => warning);

            if (warnings.Length == 0)
            {
                return declaration;
            }

            return Snippet.Blank.Combine(
                options,
                Snippet.From(options, $"#pragma warning disable {warnings}"),
                declaration,
                Snippet.From(options, $"#pragma warning restore {warnings}"));
        }

        private Snippet.Options FormatBlockStyle(Snippet.Options options)
        {
            if (Body.IsSingleLine && options.Block.Inline.IsLambda)
            {
                return options.WithBlock(block => block
                    .WithInline(Styles.SingleLine));
            }

            return options;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Constructor)} {{ " +
                $"{nameof(Attributes)} = `{DebuggerDisplayFormatter.Format(Attributes)}`, " +
                $"{nameof(Arguments)} = `{DebuggerDisplayFormatter.Format(Arguments)}`, " +
                $"{nameof(Body)} = `{DebuggerDisplayFormatter.Format(Body)}`, " +
                $"{nameof(Extensibility)} = `{DebuggerDisplayFormatter.Format(Extensibility)}`, " +
                $"{nameof(Initializer)} = `{DebuggerDisplayFormatter.Format(Initializer)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Parameters)} = `{DebuggerDisplayFormatter.Format(Parameters)}`, " +
                $"{nameof(Scope)} = `{DebuggerDisplayFormatter.Format(Scope)}`, " +
                $"{nameof(SuppressedWarnings)} = `{DebuggerDisplayFormatter.Format(SuppressedWarnings)}` }}";
        }
    }
}