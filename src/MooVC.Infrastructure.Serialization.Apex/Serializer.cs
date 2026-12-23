namespace MooVC.Infrastructure.Serialization.Apex;

using System.Diagnostics;
using global::Apex.Serialization;
using MooVC.Compression;
using MooVC.Serialization;
using MooVC.Serialization.Configuration;
using static global::Apex.Serialization.Binary;

/// <summary>
/// Provides Apex binary serialization.
/// </summary>
/// <remarks>
/// Wraps the Apex <see cref="IBinary" /> serializer and integrates with MooVC compression via <see cref="SynchronousSerializer" />.
/// </remarks>
[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
public sealed partial class Serializer
    : SynchronousSerializer,
      IDisposable
{
    /// <summary>
    /// Identifies the Apex binary serialization format in configuration.
    /// </summary>
    public static readonly Type Apex = "Apex";

    private readonly IBinary _binary;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="Serializer"/> class.
    /// </summary>
    /// <param name="compressor">The optional stream compressor.</param>
    /// <param name="settings">The Apex serializer settings.</param>
    public Serializer(ICompressor? compressor = default, Settings? settings = default)
        : base(compressor: compressor)
    {
        settings ??= new Settings();

        _binary = Create(settings);
    }

    /// <summary>
    /// Releases managed resources used by the serializer.
    /// </summary>
    public void Dispose()
    {
        Dispose(isDisposing: true);

        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    protected override T PerformDeserialize<T>(Stream source)
    {
        return _binary.Read<T>(source);
    }

    /// <inheritdoc/>
    protected override void PerformSerialize<T>(T instance, Stream target)
    {
        _binary.Write(instance, target);
    }

    private void Dispose(bool isDisposing)
    {
        if (!_isDisposed)
        {
            if (isDisposing)
            {
                _binary.Dispose();
            }

            _isDisposed = true;
        }
    }

    private string GetDebuggerDisplay()
    {
        return $"{nameof(Serializer)} {{ {GetHashCode()} }}";
    }
}