using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.StoryForge;
using TheSingularityWorkshop.FSM_Serialization;

namespace StoryBuilder.Persistence;

/// <summary>
/// A source-manifest identity map stored inside the aggregate authoring snapshot and bound
/// to the exact nested SBW1 workspace bytes.
/// </summary>
public sealed class StoryBuilderSourceIdentityMap
{
    public StoryBuilderSourceIdentityMap(
        string sourcePath,
        string sourceBlobSha,
        IReadOnlyDictionary<string, Guid> sourceSectionIds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceBlobSha);
        ArgumentNullException.ThrowIfNull(sourceSectionIds);
        if (sourceSectionIds.Count == 0)
            throw new InvalidDataException("The source identity map cannot be empty.");
        if (sourceSectionIds.Any(pair => string.IsNullOrWhiteSpace(pair.Key) || pair.Value == Guid.Empty))
            throw new InvalidDataException("The source identity map contains an empty source ID or section ID.");
        if (sourceSectionIds.Values.Distinct().Count() != sourceSectionIds.Count)
            throw new InvalidDataException("The source identity map maps multiple source IDs to the same manuscript section.");

        SourcePath = sourcePath;
        SourceBlobSha = sourceBlobSha;
        SourceSectionIds = new ReadOnlyDictionary<string, Guid>(
            sourceSectionIds.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal));
    }

    public string SourcePath { get; }
    public string SourceBlobSha { get; }
    public IReadOnlyDictionary<string, Guid> SourceSectionIds { get; }
}

/// <summary>
/// One versioned authoring snapshot containing the canonical StoryWorkspace and the
/// independently-owned Story Forge temporal archive. The nested documents retain their
/// own format versions and validation rules.
/// </summary>
public sealed class StoryBuilderAuthoringBinaryDocument : IBinarySerializable
{
    private const int LegacyFormatVersion = 1;
    private const int FormatVersion = 2;
    private const int MaxNestedDocumentBytes = 256 * 1024 * 1024;
    private static readonly byte[] Magic = Encoding.ASCII.GetBytes("SBA1");

    public StoryBuilderAuthoringBinaryDocument()
    {
    }

    public StoryBuilderAuthoringBinaryDocument(
        StoryWorkspaceBinaryDocument workspace,
        StoryForgeArchive storyForge,
        StoryBuilderSourceIdentityMap? sourceIdentityMap = null)
    {
        Workspace = workspace ?? throw new ArgumentNullException(nameof(workspace));
        StoryForge = storyForge ?? throw new ArgumentNullException(nameof(storyForge));
        SourceIdentityMap = sourceIdentityMap;
    }

    public StoryBuilderAuthoringBinaryDocument(
        StoryBuilderSession session,
        StoryForgeArchive storyForge,
        StoryBuilderSourceIdentityMap? sourceIdentityMap = null)
        : this(StoryWorkspaceBinaryDocument.FromSession(session), storyForge, sourceIdentityMap)
    {
    }

    /// <summary>The canonical workspace document, including its vocabulary mappings.</summary>
    public StoryWorkspaceBinaryDocument Workspace { get; private set; } = new();

    /// <summary>Standalone Story Forge records, not a duplicate of the workspace projection.</summary>
    public StoryForgeArchive StoryForge { get; private set; } = new();

    /// <summary>Optional source identity map, integrity-bound to the exact nested workspace payload.</summary>
    public StoryBuilderSourceIdentityMap? SourceIdentityMap { get; private set; }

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
        if (SourceIdentityMap is not null)
            ValidateSourceIdentityMap(Workspace.Workspace, SourceIdentityMap);

        stream.Write(Magic);
        BinaryCodec.WriteInt32(stream, FormatVersion);
        WriteNested(stream, workspaceBytes, "workspace");
        WriteNested(stream, storyForgeBytes, "Story Forge archive");
        BinaryCodec.WriteBoolean(stream, SourceIdentityMap is not null);
        if (SourceIdentityMap is not null)
            WriteSourceIdentityMap(stream, workspaceBytes, SourceIdentityMap);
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
        if (version is not (LegacyFormatVersion or FormatVersion))
            throw new InvalidDataException($"Unsupported StoryBuilder authoring snapshot version: {version}.");

        var workspaceBytes = ReadNested(stream, "workspace");
        var storyForgeBytes = ReadNested(stream, "Story Forge archive");

        var workspace = new StoryWorkspaceBinaryDocument();
        using (var workspaceStream = new MemoryBinaryStream(workspaceBytes))
            workspace.Unpack(workspaceStream);

        var storyForge = new StoryForgeBinaryDocument();
        using (var storyForgeStream = new MemoryBinaryStream(storyForgeBytes))
            storyForge.Unpack(storyForgeStream);

        var sourceIdentityMap = version >= FormatVersion && BinaryCodec.ReadBoolean(stream)
            ? ReadSourceIdentityMap(stream, workspace.Workspace, workspaceBytes)
            : null;

        if (stream.Position != stream.Length)
            throw new InvalidDataException("The StoryBuilder authoring snapshot contains trailing bytes.");

        Workspace = workspace;
        StoryForge = storyForge.Archive;
        SourceIdentityMap = sourceIdentityMap;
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

    private static void WriteSourceIdentityMap(
        IBinaryStream stream,
        byte[] workspaceBytes,
        StoryBuilderSourceIdentityMap identityMap)
    {
        BinaryCodec.WriteString(stream, identityMap.SourcePath);
        BinaryCodec.WriteString(stream, identityMap.SourceBlobSha);
        BinaryCodec.WriteString(stream, Convert.ToHexString(SHA256.HashData(workspaceBytes)));
        BinaryCodec.WriteCount(stream, identityMap.SourceSectionIds.Count);
        foreach (var pair in identityMap.SourceSectionIds.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            BinaryCodec.WriteString(stream, pair.Key);
            BinaryCodec.WriteGuid(stream, pair.Value);
        }
    }

    private static StoryBuilderSourceIdentityMap ReadSourceIdentityMap(
        IBinaryStream stream,
        StoryWorkspace workspace,
        byte[] workspaceBytes)
    {
        var sourcePath = BinaryCodec.ReadRequiredString(stream, "SourceIdentityMap.SourcePath");
        var sourceBlobSha = BinaryCodec.ReadRequiredString(stream, "SourceIdentityMap.SourceBlobSha");
        var workspaceSha256 = BinaryCodec.ReadRequiredString(stream, "SourceIdentityMap.WorkspaceSha256");
        var actualHash = Convert.ToHexString(SHA256.HashData(workspaceBytes));
        if (!string.Equals(actualHash, workspaceSha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The source identity map does not match the nested workspace content.");

        var count = BinaryCodec.ReadCount(stream);
        if (count == 0)
            throw new InvalidDataException("The source identity map cannot be empty.");
        var mappings = new Dictionary<string, Guid>(StringComparer.Ordinal);
        for (var index = 0; index < count; index++)
        {
            var sourceId = BinaryCodec.ReadRequiredString(stream, "SourceIdentityMap.SourceId");
            var sectionId = BinaryCodec.ReadGuid(stream);
            if (!mappings.TryAdd(sourceId, sectionId))
                throw new InvalidDataException($"Duplicate source identity map key '{sourceId}'.");
        }

        var identityMap = new StoryBuilderSourceIdentityMap(sourcePath, sourceBlobSha, mappings);
        ValidateSourceIdentityMap(workspace, identityMap);
        return identityMap;
    }

    private static void ValidateSourceIdentityMap(
        StoryWorkspace workspace,
        StoryBuilderSourceIdentityMap identityMap)
    {
        var sectionIds = workspace.Manuscripts
            .SelectMany(manuscript => manuscript.Sections)
            .Select(section => section.Id)
            .ToHashSet();
        if (identityMap.SourceSectionIds.Values.Any(sectionId => !sectionIds.Contains(sectionId)))
            throw new InvalidDataException("The source identity map references a manuscript section missing from the workspace.");
    }
}
