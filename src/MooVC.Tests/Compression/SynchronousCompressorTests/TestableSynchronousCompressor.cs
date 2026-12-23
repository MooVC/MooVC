namespace MooVC.Compression.SynchronousCompressorTests;

using System.Diagnostics.CodeAnalysis;
using System.IO;
using MooVC.IO;

internal sealed class TestableSynchronousCompressor
    : SynchronousCompressor
{
    public bool WasProcessingStarted { get; private set; }

    [SuppressMessage("Major Code Smell", "S1854:Unused assignments should be removed", Justification = "Assignment is used.")]
    protected override Stream PerformCompress(Stream source)
    {
        WasProcessingStarted = true;

        return new MemoryStream([.. source.GetBytes().Select(@byte => ++@byte)]);
    }

    [SuppressMessage("Major Code Smell", "S1854:Unused assignments should be removed", Justification = "Assignment is used.")]
    protected override Stream PerformDecompress(Stream source)
    {
        WasProcessingStarted = true;

        return new MemoryStream([.. source.GetBytes().Select(@byte => --@byte)]);
    }
}