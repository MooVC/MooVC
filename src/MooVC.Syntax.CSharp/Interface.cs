namespace MooVC.Syntax.CSharp
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.Diagnostics;
    using System.Linq;
    using Fluentify;
    using MooVC.Syntax.CSharp.Syntax;
    using MooVC.Syntax.Formatting;
    using Valuify;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a C# interface declaration model.
    /// </summary>
    /// <example>
    /// <code>
    /// Interface writer = Type.New&lt;Interface&gt;()
    ///     .Named("IMessageWriter")
    ///     .WithMethods(method =&gt; method
    ///         .Named("Write")
    ///         .Accepts((Name: "Message", Type: typeof(string)))
    ///         .Returns(Result.Void))
    ///     .IsPartial(false);
    /// // public interface IMessageWriter
    /// // {
    /// //     void Write(string message);
    /// // }
    /// </code>
    /// </example>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Interface
        : Type
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Interface Undefined = new Interface();

        private const string Separator = " ";

        /// <summary>
        /// Gets a value indicating whether the Interface is undefined.
        /// </summary>
        /// <value>A value indicating whether the Interface is undefined.</value>
        [Ignore]
        public override bool IsUndefined => this == Undefined;

        /// <summary>
        /// Performs the perform to snippet operation for the C# type syntax.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <returns>The snippet.</returns>
        protected override Snippet PerformToSnippet(Options options)
        {
            Snippet signature = GetSignature(options);

            var events = Events.ToSnippet(options.Events.WithImplied(Scopes.Public));
            var indexers = Indexers.ToSnippet(options.Indexers.WithImplied(Scopes.Public));
            var properties = Properties.ToSnippet(options.Properties.WithImplied(Scopes.Public));

            var methods = Methods
                .Select(method => method.Returns(result => result.WithMode(Result.Modes.Synchronous)))
                .ToImmutableArray()
                .ToSnippet(options.Methods.WithImplied(Scopes.Public));

            var elements = new Snippet[] { events, properties, indexers, methods };
            IEnumerable<Snippet> types = Types.Select(type => type.ToSnippet(options));
            Snippet body = Snippet.Blank.Combine(options, elements.Concat(types).ToArray());

            return body.Block(options.Snippets, signature);
        }

        private Snippet GetSignature(Options options)
        {
            var attributes = Attributes.ToSnippet(options);

            Snippet clauses = Declaration.Arguments.IsDefaultOrEmpty
                ? Snippet.Empty
                : Snippet.Empty.Combine(options, Declaration.Arguments.Select(parameter => parameter.ToSnippet(options)).ToArray());

            string name = Declaration.ToSnippet(options, parameter => parameter.ToVariantName());
            string partial = IsPartial.Partial();
            string scope = Scope;
            string signature = Separator.Combine(scope, partial, $"interface {name}");

            Snippet declaration = Snippet
                .From(options, signature)
                .Prepend(options, attributes);

            if (!clauses.IsEmpty)
            {
                return clauses
                    .Shift(options)
                    .Prepend(options, Environment.NewLine)
                    .Prepend(options, declaration);
            }

            return declaration;
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Interface)} {{ " +
                $"{nameof(Attributes)} = `{DebuggerDisplayFormatter.Format(Attributes)}`, " +
                $"{nameof(Declaration)} = `{DebuggerDisplayFormatter.Format(Declaration)}`, " +
                $"{nameof(Events)} = `{DebuggerDisplayFormatter.Format(Events)}`, " +
                $"{nameof(Indexers)} = `{DebuggerDisplayFormatter.Format(Indexers)}`, " +
                $"{nameof(Interfaces)} = `{DebuggerDisplayFormatter.Format(Interfaces)}`, " +
                $"{nameof(IsPartial)} = `{DebuggerDisplayFormatter.Format(IsPartial)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Methods)} = `{DebuggerDisplayFormatter.Format(Methods)}`, " +
                $"{nameof(Operators)} = `{DebuggerDisplayFormatter.Format(Operators)}`, " +
                $"{nameof(Properties)} = `{DebuggerDisplayFormatter.Format(Properties)}`, " +
                $"{nameof(Scope)} = `{DebuggerDisplayFormatter.Format(Scope)}`, " +
                $"{nameof(Types)} = `{DebuggerDisplayFormatter.Format(Types)}` }}";
        }
    }
}