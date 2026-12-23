namespace MooVC.Linq
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Runtime.CompilerServices;

    public static partial class IEnumerableExtensions
    {
        /// <summary>
        /// Determines whether an enumerable sequence is <see langword="null" /> or empty.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the enumerable sequence.</typeparam>
        /// <param name="source">The enumerable sequence to check for emptiness.</param>
        /// <returns><see langword="true" /> if the enumerable sequence is <see langword="null" /> or has no elements, or <see langword="false" /> if it is populated with at least one element.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#if NET6_0_OR_GREATER
        public static bool IsNullOrEmpty<T>([NotNullWhen(false)] this IEnumerable<T> source)
#else
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> source)
#endif
        {
            if (source is null)
            {
                return true;
            }

            return source.IsEmpty();
        }
    }
}