namespace MooVC.Syntax.CSharp
{
    using Light.GuardClauses;
    using static MooVC.Syntax.CSharp.Symbol_Resources;
    using CType = System.Type;

    public partial class Symbol
    {
        /// <summary>
        /// Wraps the Result in a type.
        /// </summary>
        /// <param name="wrapper">The wrapper.</param>
        /// <returns>The result.</returns>
        public Symbol As(CType wrapper)
        {
            _ = wrapper.MustNotBeNull(message: AsWrapperRequired.Format(this));

            return new Symbol()
                .Named(wrapper)
                .WithArguments(this);
        }
    }
}