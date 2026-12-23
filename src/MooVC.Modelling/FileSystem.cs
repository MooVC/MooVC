namespace MooVC.Modelling
{
    using System.Diagnostics;
    using System.IO;
    using Light.GuardClauses;
    using static MooVC.Modelling.FileSystem_Resources;

    /// <summary>
    /// Provides file system operations for modelling writers.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed class FileSystem
        : IFileSystem
    {
        /// <summary>
        /// Gets the current working directory.
        /// </summary>
        /// <returns>The current working directory.</returns>
        public string GetCurrentDirectory()
        {
            return Directory.GetCurrentDirectory();
        }

        /// <summary>
        /// Creates a directory at the provided path.
        /// </summary>
        /// <param name="path">The directory path to create.</param>
        public void CreateDirectory(string path)
        {
            _ = Directory.CreateDirectory(path.MustNotBeNullOrEmpty(message: FileSystemPathEmpty));
        }

        /// <summary>
        /// Creates a writable file stream at the provided path.
        /// </summary>
        /// <param name="path">The file path to create.</param>
        /// <param name="bufferSize">The buffer size to use.</param>
        /// <returns>The file stream.</returns>
        public Stream CreateFileStream(string path, int bufferSize)
        {
            return new FileStream(
                path.MustNotBeNullOrEmpty(message: FileSystemPathEmpty),
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize.MustNotBeNegative(message: FileBufferSizeInvalid),
                true);
        }

        /// <summary>
        /// Gets the directory name for the provided path.
        /// </summary>
        /// <param name="path">The path to evaluate.</param>
        /// <returns>The directory name, if available.</returns>
        public string GetDirectoryName(string path)
        {
            return Path.GetDirectoryName(path.MustNotBeNull(message: FileSystemPathRequired));
        }

        /// <summary>
        /// Gets the full path for the provided path.
        /// </summary>
        /// <param name="path">The path to resolve.</param>
        /// <returns>The full path.</returns>
        public string GetFullPath(string path)
        {
            return Path.GetFullPath(path.MustNotBeNullOrEmpty(message: FileSystemPathEmpty));
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(FileSystem)} {{ {GetHashCode()} }}";
        }
    }
}