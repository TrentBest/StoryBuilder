namespace StoryBuilder.Core.Models;

/// <summary>
/// An explicit human decision over one exact, edition-bound publication snapshot.
/// This is an attribution record, not a cryptographic signature or proof of identity.
/// </summary>
public sealed record PublicationApprovalAttestation
{
    public int SchemaVersion { get; init; } = 1;
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid PublishedEditionId { get; init; }
    public string PublishedEditionContentSha256 { get; init; } = string.Empty;
    public Guid PublicationSnapshotId { get; init; }
    public string PublicationSnapshotContentSha256 { get; init; } = string.Empty;
    public string Approver { get; init; } = string.Empty;
    public DateTimeOffset DecidedAtUtc { get; init; }
    public PublicationApprovalDecision Decision { get; init; }
    public string? Notes { get; init; }
}

/// <summary>The explicit author decision recorded against a publication snapshot.</summary>
public enum PublicationApprovalDecision
{
    Unspecified = 0,
    Approved = 1,
    Rejected = 2
}
