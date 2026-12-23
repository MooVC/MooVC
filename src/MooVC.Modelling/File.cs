namespace MooVC.Modelling
{
    using System.Diagnostics;
    using Light.GuardClauses;
    using Valuify;
    using static System.IO.Path;
    using static MooVC.Modelling.File_Resources;

    /// <summary>
    /// Represents a file to be written by a modelling writer.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Valuify]
    public sealed partial class File
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="File"/> class.
        /// </summary>
        /// <param name="content">The file content.</param>
        /// <param name="extension">The file extension.</param>
        /// <param name="name">The file name without extension.</param>
        /// <param name="path">The file path relative to the output root.</param>
        public File(string content, string extension, string name, string path)
        {
            Content = content.MustNotBeNull(message: FileContentRequired);
            Extension = extension.MustNotBeNull(message: FileExtensionRequired);
            Name = name.MustNotBeNull(message: FileNameRequired);
            Path = path.MustNotBeNull(message: FilePathRequired);
        }

        /// <summary>
        /// Gets the file content.
        /// </summary>
        /// <value>The text to write to the file.</value>
        public string Content { get; }

        /// <summary>
        /// Gets the file extension.
        /// </summary>
        /// <value>The suffix appended after the period in <see cref="FullName"/>.</value>
        public string Extension { get; }

        /// <summary>
        /// Gets the file name including the extension.
        /// </summary>
        /// <value>The <see cref="Name"/> and <see cref="Extension"/> separated by a period.</value>
        [Ignore]
        public string FullName => string.Concat(Name, ".", Extension);

        /// <summary>
        /// Gets the file path including the file name.
        /// </summary>
        /// <value>The <see cref="FullName"/> combined with its directory in <see cref="Path"/>.</value>
        [Ignore]
        public string FullPath => Combine(Path, FullName);

        /// <summary>
        /// Gets the file name without extension.
        /// </summary>
        /// <value>The base name used to construct <see cref="FullName"/>.</value>
        public string Name { get; }

        /// <summary>
        /// Gets the file path relative to the output root.
        /// </summary>
        /// <value>The directory relative to the output root, or an empty string for the root itself.</value>
        public string Path { get; }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(File)} {{ " +
                $"{nameof(Content)} = `{DebuggerDisplayFormatter.Format(Content)}`, " +
                $"{nameof(Extension)} = `{DebuggerDisplayFormatter.Format(Extension)}`, " +
                $"{nameof(FullName)} = `{DebuggerDisplayFormatter.Format(FullName)}`, " +
                $"{nameof(FullPath)} = `{DebuggerDisplayFormatter.Format(FullPath)}`, " +
                $"{nameof(Name)} = `{DebuggerDisplayFormatter.Format(Name)}`, " +
                $"{nameof(Path)} = `{DebuggerDisplayFormatter.Format(Path)}` }}";
        }
    }
}