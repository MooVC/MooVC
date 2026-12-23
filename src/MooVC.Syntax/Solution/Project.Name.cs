namespace MooVC.Syntax.Solution
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Text.RegularExpressions;
    using Fluentify;
    using Light.GuardClauses;
    using Monify;
    using static MooVC.Syntax.Solution.Project_Resources;

    public partial class Project
    {
        /// <summary>
        /// Represents the display name of a solution project entry.
        /// </summary>
        [Monify(Type = typeof(string))]
        [SkipAutoInitialization]
        public sealed partial class Name
            : IValidatableObject
        {
            /// <summary>
            /// Represents an unspecified project display name.
            /// </summary>
            public static readonly Name Unnamed = string.Empty;

            private static readonly Regex _rule = new Regex(
                @"^(?![ .])(?!.*[ .]$)[^\\/:*?""<>|]+$",
                RegexOptions.Compiled | RegexOptions.CultureInvariant,
                TimeSpan.FromSeconds(1));

            /// <summary>
            /// Gets a value indicating whether the project display name is unspecified.
            /// </summary>
            /// <value><see langword="true"/> if this name equals <see cref="Unnamed"/>.</value>
            public bool IsUnnamed => this == Unnamed;

            /// <summary>
            /// Checks the project display name for invalid characters and leading or trailing spaces or periods.
            /// </summary>
            /// <param name="validationContext">The context for validating the project display name.</param>
            /// <returns>
            /// A sequence containing one error if the name is invalid. The sequence is empty for a valid or unspecified name.
            /// </returns>
            /// <exception cref="ArgumentNullException">
            /// <paramref name="validationContext"/> is <see langword="null"/>.
            /// </exception>
            public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
            {
                _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

                return Validate();

                IEnumerable<ValidationResult> Validate()
                {
                    if (IsUnnamed)
                    {
                        yield break;
                    }

                    if (_value is null || !_rule.IsMatch(_value))
                    {
                        yield return new ValidationResult(
                            NameValidateValueInvalid.Format(nameof(DisplayName), nameof(Project), _value),
                            new[] { nameof(Name) });
                    }
                }
            }
        }
    }
}