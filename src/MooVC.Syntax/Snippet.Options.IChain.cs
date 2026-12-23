namespace MooVC.Syntax
{
    using System.Collections.Immutable;

    public partial class Snippet
    {
        public partial class Options
        {
            /// <summary>
            /// Defines a strategy for chaining snippet lines during formatting.
            /// </summary>
            public interface IChain
            {
                /// <summary>
                /// Wraps a source line according to this formatting strategy.
                /// </summary>
                /// <param name="line">The source line to format.</param>
                /// <param name="options">The formatting options for the snippet.</param>
                /// <returns>The resulting lines, or the original line as a single element when no split applies.</returns>
                ImmutableArray<string> Chain(string line, Options options);
            }
        }
    }
}