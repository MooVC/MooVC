namespace MooVC.Syntax.Solution
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using System.Xml.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.Solution.Solution_Resources;
    using Ignore = Valuify.IgnoreAttribute;
    using ProjectReference = MooVC.Syntax.Solution.Project;

    /// <summary>
    /// Represents a syntax construct solution.
    /// </summary>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Solution
        : Construct
    {
        /// <summary>
        /// Gets the undefined instance.
        /// </summary>
        public static readonly Solution Undefined = new Solution();

        /// <summary>
        /// Gets the configurations on the Solution.
        /// </summary>
        /// <value>The configurations.</value>
        public Configurations Configurations { get; internal set; } = Configurations.Default;

        /// <summary>
        /// Gets the files on the Solution.
        /// </summary>
        /// <value>The files.</value>
        public ImmutableArray<File> Files { get; internal set; } = ImmutableArray<File>.Empty;

        /// <summary>
        /// Gets the folders on the Solution.
        /// </summary>
        /// <value>The folders.</value>
        public ImmutableArray<Folder> Folders { get; internal set; } = ImmutableArray<Folder>.Empty;

        /// <summary>
        /// Gets the items on the Solution.
        /// </summary>
        /// <value>The items.</value>
        public ImmutableArray<Item> Items { get; internal set; } = ImmutableArray<Item>.Empty;

        /// <summary>
        /// Gets the projects on the Solution.
        /// </summary>
        /// <value>The projects.</value>
        public ImmutableArray<ProjectReference> Projects { get; internal set; } = ImmutableArray<ProjectReference>.Empty;

        /// <summary>
        /// Gets the properties on the Solution.
        /// </summary>
        /// <value>The properties.</value>
        public ImmutableArray<Property> Properties { get; internal set; } = ImmutableArray<Property>.Empty;

        /// <summary>
        /// Gets a value indicating whether the Solution is undefined.
        /// </summary>
        /// <value>A value indicating whether the Solution is undefined.</value>
        [Ignore]
        public override bool IsUndefined => this == Undefined;

        /// <summary>
        /// Creates an XML document for the Solution.
        /// </summary>
        /// <returns>The generated XML document.</returns>
        public XDocument ToDocument()
        {
            if (IsUndefined)
            {
                return new XDocument();
            }

            var elements = new List<XElement>();

            AppendConfiguration(elements);
            AppendItems(elements);
            AppendProjects(elements);
            AppendProperties(elements);

            var declaration = new XDeclaration("1.0", "utf-8", "yes");
            var solution = new XElement(nameof(Solution), elements);

            return new XDocument(declaration, solution);
        }

        /// <summary>
        /// Returns the string representation of the Solution.
        /// </summary>
        /// <returns>The string representation.</returns>
        public override string ToString()
        {
            if (IsUndefined)
            {
                return string.Empty;
            }

            return ToDocument().ToString();
        }

        /// <summary>
        /// Validates the Solution.
        /// </summary>
        /// <remarks>Required members include: Configurations, Files, Folders, Items, Projects, Properties.</remarks>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The validation results.</returns>
        public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefined)
            {
                return Array.Empty<ValidationResult>();
            }

            return validationContext
                .Include(nameof(Configurations), Configurations)
                .AndIf(!Files.IsDefaultOrEmpty, nameof(Files), file => !file.IsUndefined, Files)
                .AndIf(!Folders.IsDefaultOrEmpty, nameof(Folders), folder => !folder.IsUndefined, Folders)
                .AndIf(!Items.IsDefaultOrEmpty, nameof(Items), item => !item.IsUndefined, Items)
                .AndIf(!Projects.IsDefaultOrEmpty, nameof(Projects), project => !project.IsUndefined, Projects)
                .AndIf(!Properties.IsDefaultOrEmpty, nameof(Properties), property => !property.IsUndefined, Properties)
                .Results;
        }

        private void AppendConfiguration(List<XElement> elements)
        {
            if (!Configurations.IsDefault)
            {
                elements.Add(new XElement(nameof(Configurations), Configurations.ToFragments()));
            }
        }

        private void AppendItems(List<XElement> elements)
        {
            ImmutableArray<XElement> files = Files.Get(file => !file.IsUndefined);
            ImmutableArray<XElement> folders = Folders.Get(folder => !folder.IsUndefined);
            ImmutableArray<XElement> items = Items.Get(item => !item.IsUndefined);

            if (!(files.IsDefaultOrEmpty && folders.IsEmpty && items.IsDefaultOrEmpty))
            {
                elements.Add(new XElement(nameof(Items), files.Concat(folders).Concat(items)));
            }
        }

        private void AppendProperties(List<XElement> elements)
        {
            ImmutableArray<XElement> properties = Properties.Get(property => !property.IsUndefined);

            if (!properties.IsDefaultOrEmpty)
            {
                elements.Add(new XElement(nameof(Properties), properties));
            }
        }

        private void AppendProjects(List<XElement> elements)
        {
            ImmutableArray<XElement> projects = Projects.Get(project => !project.IsUndefined);

            if (!projects.IsDefaultOrEmpty)
            {
                elements.Add(new XElement(nameof(Projects), projects));
            }
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Solution)} {{ " +
                $"{nameof(Configurations)} = `{DebuggerDisplayFormatter.Format(Configurations)}`, " +
                $"{nameof(Files)} = `{DebuggerDisplayFormatter.Format(Files)}`, " +
                $"{nameof(Folders)} = `{DebuggerDisplayFormatter.Format(Folders)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}`, " +
                $"{nameof(Items)} = `{DebuggerDisplayFormatter.Format(Items)}`, " +
                $"{nameof(Projects)} = `{DebuggerDisplayFormatter.Format(Projects)}`, " +
                $"{nameof(Properties)} = `{DebuggerDisplayFormatter.Format(Properties)}` }}";
        }
    }
}