namespace MooVC.Syntax.CSharp
{
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax.Formatting;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Event_Resources;
    using static MooVC.Syntax.Snippet.Options.Blocks;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents an event declaration model.
    /// </summary>
    /// <remarks>
    /// Implicit conversions create an instance from a <c>(Name Name, Symbol Handler)</c> tuple. The tuple sets the
    /// event identifier and the delegate type symbol, including namespace or generic information.
    /// </remarks>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Event
        : IEnumerable<Qualifier>,
          IValidatableObject
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Event Undefined = new Event();
        private const string Separator = " ";

        /// <summary>
        /// Initializes a new instance of the Event class.
        /// </summary>
        internal Event()
        {
        }

        /// <summary>
        /// Gets the behaviours on the Event.
        /// </summary>
        /// <value>The behaviours.</value>
        public Methods Behaviours { get; internal set; } = Methods.Default;

        /// <summary>
        /// Gets the extensibility on the Event.
        /// </summary>
        /// <value>The extensibility.</value>
        public Modifiers Extensibility { get; internal set; } = Modifiers.Implicit;

        /// <summary>
        /// Gets the handler on the Event.
        /// </summary>
        /// <value>The handler.</value>
        public Symbol Handler { get; internal set; } = Symbol.Undefined;

        /// <summary>
        /// Gets a value indicating whether the Event is undefind.
        /// </summary>
        /// <value>A value indicating whether the Event is undefind.</value>
        [Ignore]
        public bool IsUndefind => this == Undefined;

        /// <summary>
        /// Gets the name on the Event.
        /// </summary>
        /// <value>The name.</value>
        [Descriptor("Named")]
        public Name Name { get; internal set; } = Name.Unnamed;

        /// <summary>
        /// Gets the scope on the Event.
        /// </summary>
        /// <value>The scope.</value>
        public Scopes Scope { get; internal set; } = Scopes.Public;

        /// <summary>
        /// Defines an implicit conversion from <see cref="Event" /> to <see cref="string" />.
        /// </summary>
        /// <param name="event">The <see cref="Event" /> value to convert.</param>
        /// <returns>The converted <see cref="string" /> value.</returns>
        public static implicit operator string(Event @event)
        {
            _ = @event.MustNotBeNullForConversionTo(typeof(string));

            return @event.ToString();
        }

        /// <summary>
        /// Defines an implicit conversion from <see cref="Event" /> to <see cref="Snippet" />.
        /// </summary>
        /// <param name="event">The <see cref="Event" /> value to convert.</param>
        /// <returns>The converted <see cref="Snippet" /> value.</returns>
        public static implicit operator Snippet(Event @event)
        {
            _ = @event.MustNotBeNullForConversionTo(typeof(Snippet));

            return Snippet.From(@event);
        }

        /// <summary>
        /// Creates an event declaration from its name and delegate type.
        /// </summary>
        /// <param name="event">The event name and the symbol representing its handler type.</param>
        /// <returns>A public event declaration with the default accessors.</returns>
        public static implicit operator Event((Name Name, Symbol Handler) @event)
        {
            _ = @event.Name.MustNotBeNull(message: EventNameRequired);
            _ = @event.Handler.MustNotBeNull(message: EventHandlerRequired);

            return new Event()
                .Named(@event.Name)
                .WithHandler(@event.Handler);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection of symbols, starting with the handler symbol.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection of symbols.</returns>
        public IEnumerator<Qualifier> GetEnumerator()
        {
            return Handler.GetEnumerator();
        }

        /// <summary>
        /// Returns the string representation of the Event.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            return ToSnippet(Options.Default);
        }

        /// <summary>
        /// Creates a snippet representation of the C# member syntax.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The generated snippet.</returns>
        public Snippet ToSnippet(Options options)
        {
            _ = options.MustNotBeNull(message: ToSnippetOptionsRequired.Format(typeof(Event)));

            if (IsUndefind)
            {
                return Snippet.Empty;
            }

            string extensibility = Extensibility;
            string handler = Handler;
            string name = Name;
            string scope = Scope.ToString(options);
            string signature = Separator.Combine(scope, extensibility, "event", handler, name);
            var methods = Behaviours.ToSnippet(options);

            if (methods.IsEmpty)
            {
                return string.Concat(signature, ";");
            }

            Snippet.Options snippets = FormatBlockStyle(methods, options);

            return methods.Block(snippets, Snippet.From(snippets, signature));
        }

        /// <summary>
        /// Validates the Event.
        /// </summary>
        /// <remarks>Required members include: Extensibility, Handler, Name.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefind)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            IEnumerable<ValidationResult> results = Enumerable.Empty<ValidationResult>();

            if (!Extensibility.IsPermitted(
                Modifiers.Abstract,
                Modifiers.Implicit,
                Modifiers.Override,
                Modifiers.Sealed + Modifiers.Override,
                Modifiers.Static,
                Modifiers.Virtual))
            {
                results = results.Append(new ValidationResult(
                    ValidateExtensibilityInvalid.Format(nameof(Extensibility), Extensibility, nameof(Event)),
                    new[] { nameof(Extensibility) }));
            }

            return validationContext
                .Include(nameof(Handler), results, Handler)
                .And(nameof(Name), _ => !Name.IsUnnamed, Name)
                .Results;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <remarks>This method is an explicit interface implementation for <see
        /// cref="IEnumerable.GetEnumerator"/>. Use the generic <see cref="GetEnumerator"/> method for type-safe
        /// enumeration.</remarks>
        /// <returns>An <see cref="IEnumerator"/> object that can be used to iterate through the collection.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private static Snippet.Options FormatBlockStyle(Snippet methods, Snippet.Options options)
        {
            if (methods.IsSingleLine && options.Block.Inline.IsLambda)
            {
                return options.WithBlock(block => block
                    .WithInline(Styles.SingleLine));
            }

            return options;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Event)} {{ " +
                $"{nameof(Behaviours)} = `{DebuggerDisplayFormatter.Format(Behaviours)}`, " +
                $"{nameof(Extensibility)} = `{DebuggerDisplayFormatter.Format(Extensibility)}`, " +
                $"{nameof(Handler)} = `{DebuggerDisplayFormatter.Format(Handler)}`, " +
                $"{nameof(IsUndefind)} = `{DebuggerDisplayFormatter.Format(IsUndefind)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}`, " +
                $"{nameof(Scope)} = `{DebuggerDisplayFormatter.Format(Scope)}` }}";
        }
    }
}