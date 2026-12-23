namespace MooVC.Modelling
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.GuardClauses;
    using Microsoft.Extensions.Options;
    using static MooVC.Modelling.FileSystemWriter_Resources;

    /// <summary>
    /// Writes modelling files to the local file system.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed partial class FileSystemWriter
        : IWriter
    {
        private readonly IFileSystem _fileSystem;
        private readonly IOptionsSnapshot<FileSystemWriter.Options> _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileSystemWriter"/> class.
        /// </summary>
        /// <param name="fileSystem">The file system abstraction to use.</param>
        /// <param name="options">The configured writer options.</param>
        public FileSystemWriter(IFileSystem fileSystem, IOptionsSnapshot<FileSystemWriter.Options> options)
        {
            _fileSystem = fileSystem.MustNotBeNull(message: WriteFileSystemRequired);
            _options = options.MustNotBeNull(message: WriteOptionsRequired);
        }

        /// <summary>
        /// Writes each file as UTF-8 text in the file system.
        /// </summary>
        /// <param name="files">The asynchronous sequence of files to write.</param>
        /// <param name="stream">
        /// A stream used to determine the output root. The writer uses the directory of a <see cref="FileStream"/>
        /// when available and the current directory otherwise. The stream itself receives no data.
        /// </param>
        /// <param name="cancellationToken">A token that can cancel file enumeration and writing.</param>
        /// <returns>A task that completes when all files have been written.</returns>
        /// <exception cref="OperationCanceledException">Cancellation was requested before or during writing.</exception>
        public async Task Write(IAsyncEnumerable<File> files, Stream stream, CancellationToken cancellationToken)
        {
            _ = files.MustNotBeNull(message: WriteFilesRequired);
            _ = stream.MustNotBeNull(message: WriteStreamRequired);

            cancellationToken.ThrowIfCancellationRequested();

            string rootPath = ResolveRootPath(stream);
            IAsyncEnumerator<File> enumerator = files.GetAsyncEnumerator(cancellationToken);

            try
            {
                while (await enumerator.MoveNextAsync().ConfigureAwait(false))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    File file = enumerator.Current ?? throw new ArgumentNullException(nameof(files), WriteFileRequired);

                    await Write(file, rootPath, cancellationToken)
                        .ConfigureAwait(false);
                }
            }
            finally
            {
                await enumerator.DisposeAsync().ConfigureAwait(false);
            }
        }

        private string ResolveRootPath(Stream stream)
        {
            FileStream fileStream = stream as FileStream;

            if (fileStream is null)
            {
                return _fileSystem.GetCurrentDirectory();
            }

            string directoryPath = _fileSystem.GetDirectoryName(fileStream.Name);

            if (!string.IsNullOrWhiteSpace(directoryPath))
            {
                return directoryPath;
            }

            return _fileSystem.GetCurrentDirectory();
        }

        private async Task Write(File file, string rootPath, CancellationToken cancellationToken)
        {
            string filePath = _fileSystem.GetFullPath(Path.Combine(rootPath, file.FullPath));
            string directoryPath = _fileSystem.GetDirectoryName(filePath);

            if (!string.IsNullOrWhiteSpace(directoryPath))
            {
                _fileSystem.CreateDirectory(directoryPath);
            }

            byte[] contentBytes = Encoding.UTF8.GetBytes(file.Content);

            using (Stream stream = _fileSystem.CreateFileStream(filePath, _options.Value.BufferSize))
            {
#if NETSTANDARD2_0
                await stream.WriteAsync(contentBytes, 0, contentBytes.Length, cancellationToken).ConfigureAwait(false);
#else
                await stream.WriteAsync(contentBytes, cancellationToken).ConfigureAwait(false);
#endif
            }
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(FileSystemWriter)} {{ {GetHashCode()} }}";
        }
    }
}