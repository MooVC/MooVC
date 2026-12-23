namespace MooVC.Syntax.CSharp
{
    using System.Linq;
    using Light.GuardClauses;
    using static MooVC.Syntax.CSharp.DefinitionExtensions_Resources;

    public static partial class DefinitionExtensions
    {
        /// <summary>
        /// Imports all referenced qualifiers from the definition's type into the definition reference list.
        /// </summary>
        /// <param name="definition">The definition to update. Cannot be <see langword="null" />.</param>
        /// <param name="exclusions">The qualifiers to exclude. Cannot be <see langword="null" />.</param>
        /// <returns>The updated definition.</returns>
        public static Definition ImportReferences(this Definition definition, params Qualifier[] exclusions)
        {
            _ = definition.MustNotBeNull(message: ImportReferencesDefinitionRequired);
            _ = exclusions.MustNotContainNull(message: ImportExclusionsRequired);

            return definition.Enumerate(
                (qualifier, current) => exclusions.Contains(qualifier) ? current : current.Referencing(qualifier),
                definition);
        }
    }
}