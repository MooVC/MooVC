namespace MooVC.Syntax.Project
{
    using Light.GuardClauses;
    using static MooVC.Syntax.Project.ItemGroupExtensions_Resources;

    public static partial class ItemGroupExtensions
    {
        /// <summary>
        /// Adds a project reference item to an item group.
        /// </summary>
        /// <param name="group">The item group to update.</param>
        /// <param name="path">The project path to include.</param>
        /// <returns>The updated item group.</returns>
        public static ItemGroup WithProject(this ItemGroup group, Snippet path)
        {
            _ = group.MustNotBeNull(message: ReferenceGroupRequired);
            _ = path.MustNotBeNull(message: ReferencePathRequired);

            return group.WithItems(project => project
                .Named("ProjectReference")
                .WithInclude(path));
        }
    }
}