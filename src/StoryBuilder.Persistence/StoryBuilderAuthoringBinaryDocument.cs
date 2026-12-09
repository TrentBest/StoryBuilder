using System.Text;
using StoryBuilder.Core.Services;
using StoryBuilder.StoryForge;
using TheSingularityWorkshop.FSM_Serialization;

namespace StoryBuilder.Persistence;

/// <summary>
/// One versioned authoring snapshot containing the canonical StoryWorkspace and the
/// independently-owned Story Forge temporal archive. The nested documents retain their
/// own format versions and validation rules.
/// </summary>
public sealed class StoryBuilderAuthoringBinaryDocument : IBinarySerializable
{
    private const int FormatVersion = 1;
    private const int MaxNestedDocumentBytes = 256 * 1024 * 1024;
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("SBA1");

    public StoryBuilderAuthoringBinaryDocument()
    {
    }

    public StoryBuilderAuthoringBinaryDocument(
        StoryWorkspaceBinaryDocument workspace,
        StoryForgeArchive storyForge)
    {
        Workspace = workspace ?? throw new ArgumentNullException(nameof(workspace));
        StoryForge = storyForge ?? throw new ArgumentNullException(nameof(storyForge));
    }

    public StoryBuilderAuthoringBinaryDocument(
        StoryBuilderSession session,
        StoryForgeArchive storyForge)
        : this(StoryWorkspaceBinaryDocument.FromSession(session), storyForge)
    {
    }

    /// <summary>The canonical workspace document, including its vocabulary mappings.</summary>
    public StoryWorkspaceBinaryDocument Workspace { get; private set; } = new();

    /// <summary>Standalone Story Forge records, not a duplicate of the workspace projection.</summary>
    public StoryForgeArchive StoryForge { get; private set; } = new();

    /// <summary>Restores the canonical workspace and its vocabulary into an authoring session.</summary>
    public void RestoreWorkspaceInto(StoryBuilderSession session) =>
        Workspace.RestoreInto(session ?? throw new ArgumentNullException(nameof(session)));

    public void Pack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanWrite)
            throw new ArgumentException("The binary stream is not writable.", nameof(stream));

        var workspaceBytes = PackNested(Workspace);
        var storyForgeBytes = PackNested(new StoryForgeBinaryDocument(StoryForge));

        stream.Write(Magic);
        BinaryCodec.WriteInt32(stream, FormatVersion);
        WriteNested(stream, workspaceBytes, "workspace");
        WriteNested(stream, storyForgeBytes, "Story Forge archive");
    }

    public void Unpack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead)
            throw new ArgumentException("The binary stream is not readable.", nameof(stream));

        Span<byte> magic = stackalloc byte[4];
        BinaryCodec.ReadExactly(stream, magic);
        if (!magic.SequenceEqual(Magic))
            throw new InvalidDataException("The payload is not a StoryBuilder authoring snapshot.");

        var version = BinaryCodec.ReadInt32(stream);
        if (version != FormatVersion)
            throw new InvalidDataException($"Unsupported StoryBuilder authoring snapshot version: {version}.");

        var workspace = new StoryWorkspaceBinaryDocument();
        using (var workspaceStream = new MemoryBinaryStream(ReadNested(stream, "workspace")))
            workspace.Unpack(workspaceStream);

        var storyForge = new StoryForgeBinaryDocument();
        using (var storyForgeStream = new MemoryBinaryStream(ReadNested(stream, "Story Forge archive")))
            storyForge.Unpack(storyForgeStream);

        if (stream.Position != stream.Length)
            throw new InvalidDataException("The StoryBuilder authoring snapshot contains trailing bytes.");

        Workspace = workspace;
        StoryForge = storyForge.Archive;
    }

    private static byte[] PackNested(IBinarySerializable document)
    {
        using var memory = new MemoryBinaryStream();
        document.Pack(memory);
        var payload = memory.ToArray();
        if (payload.Length == 0 || payload.Length > MaxNestedDocumentBytes)
            throw new InvalidDataException("A nested authoring document exceeds the supported size limit.");
        return payload;
    }

    private static void WriteNested(IBinaryStream stream, byte[] payload, string field)
    {
        if (payload.Length == 0 || payload.Length > MaxNestedDocumentBytes)
            throw new InvalidDataException($"The {field} payload exceeds the supported size limit.");
        BinaryCodec.WriteInt32(stream, payload.Length);
        stream.Write(payload);
    }

    private static byte[] ReadNested(IBinaryStream stream, string field)
    {
        var length = BinaryCodec.ReadInt32(stream);
        if (length <= 0 || length > MaxNestedDocumentBytes)
            throw new InvalidDataException($"Invalid {field} payload length: {length}.");

        var payload = new byte[length];
        BinaryCodec.ReadExactly(stream, payload);
        return payload;
    }
}
