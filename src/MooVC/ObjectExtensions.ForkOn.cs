namespace MooVC
{
    using System;
    using Light.GuardClauses;
    using static MooVC.ObjectExtensions_Resources;

    public static partial class ObjectExtensions
    {
        /// <summary>
        /// Facilitates branching logic based on a predicate evaluation.
        /// </summary>
        /// <typeparam name="T">The type upon which the logic is being applied.</typeparam>
        /// <typeparam name="TResult">The type returned following the Fork operation.</typeparam>
        /// <param name="subject">The instance upon which the logic is being applied.</param>
        /// <param name="predicate">The condition that determines which path to take.</param>
        /// <param name="true">The path to be taken when <paramref name="predicate"/> yields <see langword="true"/>.</param>
        /// <param name="false">The path to be taken when <paramref name="predicate"/> yields <see langword="false"/>.</param>
        /// <remarks>Both <paramref name="true"/> and <paramref name="false"/> must be provided.</remarks>
        /// <returns>The <paramref name="subject"/> instance following application of the appropriate path.</returns>
        public static TResult ForkOn<T, TResult>(this T subject, Predicate<T> predicate, Func<T, TResult> @true, Func<T, TResult> @false)
        {
            _ = subject.MustNotBeNullReference(message: ForkOnSubjectRequired);
            _ = predicate.MustNotBeNull(message: ForkOnPredicateRequired);
            _ = @true.MustNotBeNull(nameof(@true), message: ForkOnPathsRequired);
            _ = @false.MustNotBeNull(nameof(@false), message: ForkOnPathsRequired);

            if (predicate(subject))
            {
                return @true(subject);
            }

            return @false(subject);
        }
    }
}