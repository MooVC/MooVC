namespace MooVC.Modelling.FileSystemWriterTests;

using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Options;
using static MooVC.Modelling.FileSystemWriter_Resources;
using FileObject = System.IO.File;

public sealed class WhenWriteIsCalled
{
    private const int BufferSize = 128;
    private const string Content = "Hello, MooVC!";
    private const string Extension = "txt";
    private const string Name = "example";
    private const string PathValue = "Models";
    private const string StreamName = "stream";

    [Test]
    public async Task GivenACancelledRequestThenWritingDoesNotStart()
    {
        // Arrange
        IFileSystem fileSystem = Substitute.For<IFileSystem>();
        var writer = new FileSystemWriter(fileSystem, CreateOptionsSnapshot());
        IAsyncEnumerable<File> files = Substitute.For<IAsyncEnumerable<File>>();
        await using var stream = new MemoryStream();
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        Func<Task> act = () => writer.Write(files, stream, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        _ = files.DidNotReceive().GetAsyncEnumerator(Arg.Any<CancellationToken>());
        _ = await Assert.That(fileSystem.ReceivedCalls()).IsEmpty();
        _ = await Assert.That(stream.Length).IsEqualTo(0L);
    }

    [Test]
    public async Task GivenCancellationDuringEnumerationThenNoFileIsCreated()
    {
        // Arrange
        IFileSystem fileSystem = Substitute.For<IFileSystem>();
        var writer = new FileSystemWriter(fileSystem, CreateOptionsSnapshot());
        await using var stream = new MemoryStream();
        using var cancellation = new CancellationTokenSource();

        async IAsyncEnumerable<File> Files()
        {
            await cancellation.CancelAsync();

            yield return new File(Content, Extension, Name, PathValue);
        }

        // Act
        Func<Task> act = () => writer.Write(Files(), stream, cancellation.Token);

        // Assert
        await GuardAssert.ThrowsCancellation(act, cancellation.Token);
        fileSystem.DidNotReceive().CreateDirectory(Arg.Any<string>());
        _ = fileSystem.DidNotReceive().CreateFileStream(Arg.Any<string>(), Arg.Any<int>());
    }

    [Test]
    public async Task GivenANullFileThenAnArgumentNullExceptionIsThrown()
    {
        // Arrange
        var writer = new FileSystemWriter(new InMemoryFileSystem(), CreateOptionsSnapshot());
        File? file = default;
        IAsyncEnumerable<File> files = CreateFiles(file!);
        await using var stream = new MemoryStream();

        // Act
        Func<Task> act = () => writer.Write(files, stream, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(files), WriteFileRequired);
    }

    [Test]
    public async Task GivenFilesThenContentIsWritten()
    {
        // Arrange
        File testFile = new(Content, Extension, Name, PathValue);
        IAsyncEnumerable<File> files = CreateFiles(testFile);
        var fileSystem = new InMemoryFileSystem();
        IOptionsSnapshot<FileSystemWriter.Options> optionsSnapshot = CreateOptionsSnapshot();
        IWriter writer = new FileSystemWriter(fileSystem, optionsSnapshot);
        await using var stream = new MemoryStream();
        string expectedPath = fileSystem.GetFullPath(Path.Combine(Environment.CurrentDirectory, testFile.FullPath));
        string? expectedDirectory = fileSystem.GetDirectoryName(expectedPath);

        // Act
        await writer.Write(files, stream, CancellationToken.None);

        // Assert
        bool isFound = fileSystem.TryGetFileContent(expectedPath, out byte[]? fileContent);
        _ = await Assert.That(isFound).IsTrue();
        _ = await Assert.That(fileContent).IsNotNull();
        _ = await Assert.That(Encoding.UTF8.GetString(fileContent)).IsEqualTo(Content);
        _ = await Assert.That(expectedDirectory).IsNotNull();
        _ = await Assert.That(fileSystem.CreatedDirectories).Contains(expectedDirectory);
    }

    [Test]
    public async Task GivenFileStreamThenFileStreamDirectoryIsUsedAsRootPath()
    {
        // Arrange
        File testFile = new(Content, Extension, Name, PathValue);
        IAsyncEnumerable<File> files = CreateFiles(testFile);
        var fileSystem = new InMemoryFileSystem();
        IOptionsSnapshot<FileSystemWriter.Options> optionsSnapshot = CreateOptionsSnapshot();
        IWriter writer = new FileSystemWriter(fileSystem, optionsSnapshot);
        string streamPath = Path.Combine(Environment.CurrentDirectory, StreamName);

        try
        {
            await using var stream = new FileStream(streamPath, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
            string expectedPath = fileSystem.GetFullPath(Path.Combine(Environment.CurrentDirectory, testFile.FullPath));

            // Act
            await writer.Write(files, stream, CancellationToken.None);

            // Assert
            bool isFound = fileSystem.TryGetFileContent(expectedPath, out _);
            _ = await Assert.That(isFound).IsTrue();
        }
        finally
        {
            if (FileObject.Exists(streamPath))
            {
                FileObject.Delete(streamPath);
            }
        }
    }

    [Test]
    public async Task GivenFileWithoutPathThenDirectoryIsNotCreated()
    {
        // Arrange
        File testFile = new(Content, Extension, Name, string.Empty);
        IAsyncEnumerable<File> files = CreateFiles(testFile);
        var fileSystem = new InMemoryFileSystem();
        IOptionsSnapshot<FileSystemWriter.Options> optionsSnapshot = CreateOptionsSnapshot();
        IWriter writer = new FileSystemWriter(fileSystem, optionsSnapshot);
        await using var stream = new MemoryStream();

        // Act
        await writer.Write(files, stream, CancellationToken.None);

        // Assert
        _ = await Assert.That(fileSystem.CreatedDirectories).Contains(Environment.CurrentDirectory);
        _ = await Assert.That(fileSystem.CreatedDirectories).HasSingleItem();
    }

    [Test]
    public async Task GivenFileStreamWithEmptyDirectoryNameThenCurrentDirectoryIsUsed()
    {
        // Arrange
        File testFile = new(Content, Extension, Name, PathValue);
        IAsyncEnumerable<File> files = CreateFiles(testFile);
        var fileSystem = new NullDirectoryNameFileSystem();
        IOptionsSnapshot<FileSystemWriter.Options> optionsSnapshot = CreateOptionsSnapshot();
        IWriter writer = new FileSystemWriter(fileSystem, optionsSnapshot);
        string streamPath = Path.GetTempFileName();

        try
        {
            await using var stream = new FileStream(streamPath, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
            string expectedPath = fileSystem.GetFullPath(Path.Combine(Environment.CurrentDirectory, testFile.FullPath));

            // Act
            await writer.Write(files, stream, CancellationToken.None);

            // Assert
            bool isFound = fileSystem.TryGetFileContent(expectedPath, out _);
            _ = await Assert.That(isFound).IsTrue();
        }
        finally
        {
            if (FileObject.Exists(streamPath))
            {
                FileObject.Delete(streamPath);
            }
        }
    }

    [Test]
    public async Task GivenFilePathWithoutDirectoryThenDirectoryCreationIsSkipped()
    {
        // Arrange
        File testFile = new(Content, Extension, Name, PathValue);
        IAsyncEnumerable<File> files = CreateFiles(testFile);
        var fileSystem = new NullDirectoryNameFileSystem();
        IOptionsSnapshot<FileSystemWriter.Options> optionsSnapshot = CreateOptionsSnapshot();
        IWriter writer = new FileSystemWriter(fileSystem, optionsSnapshot);
        await using var stream = new MemoryStream();

        // Act
        await writer.Write(files, stream, CancellationToken.None);

        // Assert
        _ = await Assert.That(fileSystem.CreatedDirectories).IsEmpty();
    }

    [Test]
    public async Task GivenNullFilesThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var writer = new FileSystemWriter(new InMemoryFileSystem(), CreateOptionsSnapshot());
        IAsyncEnumerable<File>? files = default;

        // Act
        Func<Task> act = () => writer.Write(files!, Stream.Null, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(files), WriteFilesRequired);
    }

    [Test]
    public async Task GivenANullStreamThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        var writer = new FileSystemWriter(new InMemoryFileSystem(), CreateOptionsSnapshot());
        Stream? stream = default;

        // Act
        Func<Task> act = () => writer.Write(CreateFiles(), stream!, CancellationToken.None);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(act, nameof(stream), WriteStreamRequired);
    }

    private static IOptionsSnapshot<FileSystemWriter.Options> CreateOptionsSnapshot()
    {
        IOptionsSnapshot<FileSystemWriter.Options> options = Substitute.For<IOptionsSnapshot<FileSystemWriter.Options>>();

        _ = options.Value.Returns(new FileSystemWriter.Options(BufferSize));

        return options;
    }

    private static async IAsyncEnumerable<File> CreateFiles(params File[] files)
    {
        foreach (File file in files)
        {
            yield return file;

            await Task.Yield();
        }
    }

    private sealed class NullDirectoryNameFileSystem
        : IFileSystem
    {
        private readonly Dictionary<string, byte[]> _fileContents = new(StringComparer.Ordinal);

        public HashSet<string> CreatedDirectories { get; } = new(StringComparer.Ordinal);

        public void CreateDirectory(string path)
        {
            _ = CreatedDirectories.Add(path);
        }

        public Stream CreateFileStream(string path, int bufferSize)
        {
            return new InMemoryFileStream(path, bufferSize, _fileContents);
        }

        public string GetCurrentDirectory()
        {
            return Environment.CurrentDirectory;
        }

        public string? GetDirectoryName(string path)
        {
            return null;
        }

        public string GetFullPath(string path)
        {
            return Path.GetFullPath(path, Environment.CurrentDirectory);
        }

        public bool TryGetFileContent(string path, out byte[]? fileContent)
        {
            return _fileContents.TryGetValue(path, out fileContent);
        }
    }
}