namespace MooVC.Collections.Generic
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using Light.GuardClauses;
    using static MooVC.Collections.Generic.ICollectionExtensions_Resources;

    public static partial class ICollectionExtensions
    {
        /// <summary>
        /// Clears <paramref name="target" /> and adds the elements from <paramref name="replacements" />.
        /// </summary>
        /// <typeparam name="T">Specifies the type of elements in the collection.</typeparam>
        /// <param name="target">The collection in which the elements are to be replaced.</param>
        /// <param name="replacements">The elements to be inserted into the collection once the collection has been cleared.</param>
        /// <exception cref="ArgumentNullException">The <paramref name="target" /> is <see langword="null" />.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Replace<T>(this ICollection<T> target, IEnumerable<T> replacements)
        {
            _ = target.MustNotBeNull(message: ReplaceTargetRequired);

            target.Clear();

            if (replacements is null)
            {
                return;
            }

            target.AddRange(replacements);
        }
    }
}