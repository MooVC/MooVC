namespace MooVC.Syntax.Validation
{
    using System;
    using Light.GuardClauses;
    using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

    /// <summary>
    /// Provides guards for syntax conversions.
    /// </summary>
    public static partial class ObjectExtensions
    {
        /// <summary>
        /// Verifies that the source value is present before a conversion.
        /// </summary>
        /// <typeparam name="TFrom">The declared source type.</typeparam>
        /// <param name="from">The value to convert.</param>
        /// <param name="destinationType">The intended destination type, used in the error message.</param>
        /// <returns>The original source value.</returns>
        /// <exception cref="ArgumentNullException">The source value or destination type is <see langword="null" />.</exception>
        public static TFrom MustNotBeNullForConversionTo<TFrom>(this TFrom from, Type destinationType)
        {
            _ = destinationType.MustNotBeNull(message: ConversionDestinationRequired);

            return from.MustNotBeNullReference(() => CreateException(nameof(from)));

            ArgumentNullException CreateException(string parameterName)
            {
                return new ArgumentNullException(parameterName, ConversionSourceRequired.Format(typeof(TFrom), destinationType));
            }
        }
    }
}