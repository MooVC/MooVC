namespace MooVC.Syntax
{
    using System.Collections.Immutable;
    using System.Diagnostics;
    using Fluentify;
    using Light.GuardClauses;
    using Monify;
    using MooVC.Syntax.Validation;
    using static MooVC.Syntax.Snippet_Resources;

    public partial class Snippet
    {
        public partial class Options
        {
            /// <summary>
            /// Represents a syntax element boundary options.
            /// </summary>
            /// <remarks>
            /// Implicit conversions create an instance from an array of formatting chain steps. An empty array becomes
            /// <see cref="Default" />; otherwise, the steps are stored in order for snippet composition.
            /// </remarks>
            [AutoInitializeWith(nameof(Default))]
            [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
            [Monify(Type = typeof(ImmutableArray<IChain>))]
            public sealed partial class Strategies
            {
                /// <summary>
                /// Gets the default chaining options.
                /// </summary>
                public static readonly Strategies Default = ImmutableArray<IChain>.Empty;

                /// <summary>
                /// Initializes a new instance of the <see cref="Strategies"/> class.
                /// </summary>
                /// <param name="value">The strategies in the order they are tried when wrapping a line.</param>
                internal Strategies(ImmutableArray<IChain> value)
                {
                    _value = value;
                }

                /// <summary>
                /// Gets a value indicating whether the current instance is the default options instance.
                /// </summary>
                /// <value><see langword="true"/> if the strategy sequence equals <see cref="Default"/>.</value>
                public bool IsDefault => this == Default;

                /// <summary>
                /// Converts a chain array into a <see cref="Strategies"/> instance.
                /// </summary>
                /// <param name="options">The chain options to include.</param>
                /// <returns>The created <see cref="Strategies"/> instance.</returns>
                public static implicit operator Strategies(IChain[] options)
                {
                    _ = options.MustNotBeNullForConversionTo(typeof(Strategies));
                    _ = options.MustNotContainNull(message: SnippetChainsRequired);

                    if (options.Length == 0)
                    {
                        return Default;
                    }

                    return options.ToImmutableArray();
                }

                private string GetDebuggerDisplay()
                {
                    return $"{nameof(Strategies)} {{ {nameof(IsDefault)} = `{DebuggerDisplayFormatter.Format(IsDefault)}`, Length: {_value.Length} }}";
                }
            }
        }
    }
}