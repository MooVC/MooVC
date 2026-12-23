namespace MooVC.Syntax.Project
{
    using Light.GuardClauses;
    using static MooVC.Syntax.Project.ItemExtensions_Resources;

    /// <summary>
    /// Provides item helper extensions.
    /// </summary>
    public static partial class ItemExtensions
    {
        /// <summary>
        /// Adds metadata to an item using the provided name and value.
        /// </summary>
        /// <param name="item">The item to update.</param>
        /// <param name="name">The metadata name.</param>
        /// <param name="value">The metadata value.</param>
        /// <returns>The updated item.</returns>
        public static Item WithMetadata(this Item item, Name name, Snippet value)
        {
            _ = item.MustNotBeNull(message: MetadataItemRequired);
            _ = name.MustNotBeNull(message: MetadataNameRequired);
            _ = value.MustNotBeNull(message: MetadataValueRequired);

            return item.WithMetadata(metadata => metadata
                .Named(name)
                .WithValue(value));
        }
    }
}