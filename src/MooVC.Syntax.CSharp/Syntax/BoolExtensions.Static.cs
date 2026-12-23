namespace MooVC.Syntax.CSharp.Syntax
{
    internal static partial class BoolExtensions
    {
        /// <summary>
        /// Performs the static operation for the C# keyword syntax.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The string.</returns>
        public static string Static(this bool value)
        {
            return value
                ? "static"
                : string.Empty;
        }
    }
}