namespace MooVC.Modelling
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.IO.Compression;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.GuardClauses;
    using Microsoft.Extensions.Options;
    using static MooVC.Modelling.ZipWriter_Resources;

    /// <summary>
    /// Writes modelling files to a zip archive.
    /// </summary>
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    public sealed partial class ZipWriter
        : IWriter
    {
        private readonly IOptionsSnapshot<ZipWriter.Options> _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="ZipWriter"/> class.
        /// </summary>
        /// <param name="options">The options that specify the compression level for archive entries.</param>
        public ZipWriter(IOptionsSnapshot<ZipWriter.Options> options)
        {
            _options = options.MustNotBeNull(message: WriteOptionsRequired);
        }

        /// <summary>
        /// Writes the provided files to the target stream as a zip archive.
        /// </summary>
        /// <param name="files">The asynchronous sequence of files to add as UTF-8 text entries.</param>
        /// <param name="stream">The writable destination stream, which remains open after the archive is closed.</param>
        /// <param name="cancellationToken">A token that can cancel file enumeration and writing.</param>
        /// <returns>A task that completes when the archive has been finalized.</returns>
        /// <exception cref="OperationCanceledException">Cancellation was requested before or during writing.</exception>
        public async Task Write(IAsyncEnumerable<File> files, Stream stream, CancellationToken cancellationToken)
        {
            _ = files.MustNotBeNull(message: WriteFilesRequired);
            _ = stream.MustBeWritable(message: WriteZipStreamRequired);

            cancellationToken.ThrowIfCancellationRequested();

            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                IAsyncEnumerator<File> enumerator = files.GetAsyncEnumerator(cancellationToken);

                try
                {
                    while (await enumerator.MoveNextAsync().ConfigureAwait(false))
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        File file = enumerator.Current ?? throw new ArgumentNullException(nameof(files), WriteFileRequired);

                        await Write(archive, file, cancellationToken)
                            .ConfigureAwait(false);
                    }
                }
                finally
                {
                    await enumerator.DisposeAsync().ConfigureAwait(false);
                }
            }
        }

        private static string BuildEntryPath(File file)
        {
            return file.FullPath.Replace('\\', '/');
        }

        [SuppressMessage("Major Code Smell", "S6966:Awaitable method should be used", Justification = "Option not available in all supported versions.")]
        private async Task Write(ZipArchive archive, File file, CancellationToken cancellationToken)
        {
            string entryPath = BuildEntryPath(file);
            ZipArchiveEntry entry = archive.CreateEntry(entryPath, _options.Value.Compression);
            byte[] contentBytes = Encoding.UTF8.GetBytes(file.Content);

            using (Stream stream = entry.Open())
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
            return $"{nameof(ZipWriter)} {{ {GetHashCode()} }}";
        }
    }
}