namespace MooVC.Syntax.CSharp
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using Light.GuardClauses;
    using MooVC.Syntax.Validation;
    using static MooVC.Syntax.CSharp.Type_Resources;
    using Descriptor = Fluentify.DescriptorAttribute;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents the common base model for C# type declarations.
    /// </summary>
    public abstract partial class Type
        : IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Initializes a new instance of the Type class.
        /// </summary>
        /// <remarks>This constructor is accessible only within its containing class and derived classes
        /// within the same assembly. It is typically used to restrict instantiation to specific scenarios, such as
        /// controlled inheritance or factory patterns.</remarks>
        private protected Type()
        {
        }

        /// <summary>
        /// Gets the attributes associated with the Property.
        /// </summary>
        /// <value>The attributes.</value>
        [Descriptor("AttributedWith")]
        public ImmutableArray<Attribute> Attributes { get; internal set; } = ImmutableArray<Attribute>.Empty;

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>The name.</value>
        [Descriptor("Named")]
        public Declaration Declaration { get; internal set; } = Declaration.Unspecified;

        /// <summary>
        /// Gets the events on the Type.
        /// </summary>
        /// <value>The events.</value>
        public ImmutableArray<Event> Events { get; internal set; } = ImmutableArray<Event>.Empty;

        /// <summary>
        /// Gets the indexers on the Type.
        /// </summary>
        /// <value>The indexers.</value>
        public ImmutableArray<Indexer> Indexers { get; internal set; } = ImmutableArray<Indexer>.Empty;

        /// <summary>
        /// Gets the interfaces on the Type.
        /// </summary>
        /// <value>The interfaces.</value>
        [Descriptor("Implements")]
        public ImmutableArray<Symbol> Interfaces { get; internal set; } = ImmutableArray<Symbol>.Empty;

        /// <summary>
        /// Gets a value indicating whether the Type is partial.
        /// </summary>
        /// <value>A value indicating whether the Type is partial.</value>
        public bool IsPartial { get; internal set; } = true;

        /// <summary>
        /// Gets a value indicating whether the Construct is undefined.
        /// </summary>
        /// <value>A value indicating whether the Construct is undefined.</value>
        [Ignore]
        public abstract bool IsUndefined { get; }

        /// <summary>
        /// Gets the methods on the Type.
        /// </summary>
        /// <value>The methods.</value>
        public ImmutableArray<Method> Methods { get; internal set; } = ImmutableArray<Method>.Empty;

        /// <summary>
        /// Gets the operators.
        /// </summary>
        /// <value>The operators.</value>
        public Operators Operators { get; internal set; } = Operators.Undefined;

        /// <summary>
        /// Gets the properties.
        /// </summary>
        /// <value>The properties.</value>
        public ImmutableArray<Property> Properties { get; internal set; } = ImmutableArray<Property>.Empty;

        /// <summary>
        /// Gets the scope.
        /// </summary>
        /// <value>The scope.</value>
        public Scopes Scope { get; internal set; } = Scopes.Public;

        /// <summary>
        /// Gets the types defined within the type.
        /// </summary>
        /// <value>The types.</value>
        [Descriptor("Containing")]
        [SuppressMessage("Usage", "FLTFY03:Type does not utilize Fluentify", Justification = "The derived class will be annotated with it.")]
        public ImmutableArray<Type> Types { get; internal set; } = ImmutableArray<Type>.Empty;

        /// <summary>
        /// Creates a new instance of the specified type T using its parameterless constructor.
        /// </summary>
        /// <typeparam name="T">
        /// The type of object to instantiate. T must inherit from Type and provide a public parameterless constructor.
        /// </typeparam>
        /// <returns>A new instance of type T.</returns>
        public static T New<T>()
            where T : Type, new()
        {
            return new T();
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection of symbols.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection of symbols.</returns>
        public virtual IEnumerator<Qualifier> GetEnumerator()
        {
            foreach (Qualifier qualifier in Attributes
                .SelectMany(attribute => attribute)
                .Concat(Declaration)
                .Concat(Events.SelectMany(@event => @event))
                .Concat(Indexers.SelectMany(indexer => indexer))
                .Concat(Interfaces.SelectMany(@interface => @interface))
                .Concat(Methods.SelectMany(method => method))
                .Concat(Properties.SelectMany(method => method))
                .Concat(Operators)
                .Concat(Types.SelectMany(type => type)))
            {
                yield return qualifier;
            }
        }

        /// <summary>
        /// Returns the string representation of the will.
        /// </summary>
        /// <returns>The string representation.</returns>
        public sealed override string ToString()
        {
            return ToSnippet(Options.Default);
        }

        /// <summary>
        /// Creates a snippet representation of the C# type syntax.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Options options)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Type)));

            if (IsUndefined)
            {
                return Snippet.Empty;
            }

            return PerformToSnippet(options);
        }

        /// <summary>
        /// Validates the will.
        /// </summary>
        /// <remarks>Required members include: Name, Properties.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefined)
            {
                return Array.Empty<ValidationResult>();
            }

            IEnumerable<ValidationResult> results = Enumerable.Empty<ValidationResult>();

            if (Types.OfType<Class>().Any(type => !type.Extensions.IsDefaultOrEmpty))
            {
                results = results.Append(new ValidationResult(ValidateContainerInvalid, new[] { nameof(Types) }));
            }

            return validationContext
                .IncludeIf(!Attributes.IsDefaultOrEmpty, nameof(Attributes), attribute => !attribute.IsUnspecified, results, Attributes)
                .AndIf(!Events.IsDefaultOrEmpty, nameof(Events), @event => !@event.IsUndefind, Events)
                .AndIf(!Indexers.IsDefaultOrEmpty, nameof(Indexers), indexer => !indexer.IsUndefined, Indexers)
                .AndIf(!Interfaces.IsDefaultOrEmpty, nameof(Interfaces), @interface => !@interface.IsUndefined, Interfaces)
                .AndIf(!Methods.IsDefaultOrEmpty, nameof(Methods), method => !method.IsUndefined, Methods)
                .And(nameof(Declaration), _ => !Declaration.IsUnspecified, Declaration)
                .AndIf(!Properties.IsDefaultOrEmpty, nameof(Properties), property => !property.IsUndefined, Properties)
                .AndIf(!Types.IsDefaultOrEmpty, nameof(Types), type => !type.IsUndefined, Types)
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
        /// Performs the perform to snippet operation for the C# type syntax.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The snippet.</returns>
        protected abstract Snippet PerformToSnippet(Options options);

        /// <summary>
        /// Renders the members of a concrete type in the standard order, followed by its nested types.
        /// </summary>
        /// <param name="options">The formatting options for the type.</param>
        /// <param name="constructors">The constructors declared by the type.</param>
        /// <param name="fields">The fields declared by the type.</param>
        /// <returns>The combined member declarations without the enclosing braces.</returns>
        private protected Snippet RenderMembers(Options options, ImmutableArray<Constructor> constructors, ImmutableArray<Field> fields)
        {
            var members = new Snippet[]
            {
                fields.ToSnippet(options),
                constructors.ToSnippet(options, this),
                Events.ToSnippet(options),
                Properties.ToSnippet(options),
                Indexers.ToSnippet(options),
                Operators.ToSnippet(options, this),
                Methods.ToSnippet(options),
            };

            IEnumerable<Snippet> types = Types.Select(type => type.ToSnippet(options));

            return Snippet.Blank.Combine(options, members.Concat(types).ToArray());
        }
    }
}