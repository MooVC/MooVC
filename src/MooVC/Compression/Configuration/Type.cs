namespace MooVC.Compression.Configuration
{
    using Monify;

    /// <summary>
    /// Represents the type of compression strategy to use.
    /// </summary>
    [Monify(Type = typeof(string), TypeConverter = true)]
    public readonly partial struct Type
    {
    }
}