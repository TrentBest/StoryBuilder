using System.Text.Json;
using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Services;

/// <summary>
/// Creates and verifies a separate author-decision attestation for an exact immutable publication
/// snapshot. The attestation is deliberately outside the snapshot hash to avoid circular hashing.
/// </summary>
public static class PublicationApprovalService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    /// <summary>Records an explicit decision against a validated, edition-bound snapshot.</summary>
    public static PublicationApprovalAttestation RecordDecision(
        PublicationSnapshot snapshot,
        string approver,
        PublicationApprovalDecision decision,
        DateTimeOffset decidedAtUtc,
        string? notes = null)
    {
        ValidateSnapshotBinding(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(approver);
        if (decision is not (PublicationApprovalDecision.Approved or PublicationApprovalDecision.Rejected))
            throw new ArgumentOutOfRangeException(nameof(decision), "A publication decision must be explicitly Approved or Rejected.");
        if (decidedAtUtc == default || decidedAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("The decision timestamp must be a non-default UTC DateTimeOffset.", nameof(decidedAtUtc));

        return new PublicationApprovalAttestation
        {
            PublishedEditionId = snapshot.Source.PublishedEditionId!.Value,
            PublishedEditionContentSha256 = snapshot.Source.PublishedEditionContentSha256!,
            PublicationSnapshotId = snapshot.Id,
            PublicationSnapshotContentSha256 = snapshot.ContentSha256,
            Approver = approver.Trim(),
            DecidedAtUtc = decidedAtUtc,
            Decision = decision,
            Notes = notes
        };
    }

    /// <summary>
    /// Records a decision and appends its attestation to the workspace that owns the frozen edition.
    /// The attestation is created and validated before the workspace is mutated.
    /// </summary>
    public static PublicationApprovalAttestation RecordDecisionAndAppend(
        StoryWorkspace workspace,
        PublicationSnapshot snapshot,
        string approver,
        PublicationApprovalDecision decision,
        DateTimeOffset decidedAtUtc,
        string? notes = null)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        var attestation = RecordDecision(snapshot, approver, decision, decidedAtUtc, notes);
        workspace.AddPublicationApprovalAttestation(attestation);
        return attestation;
    }

    /// <summary>
    /// Returns the most recently appended decision for this exact snapshot, if one exists.
    /// Append order is authoritative within the workspace; timestamps are evidence, not ordering keys.
    /// </summary>
    public static PublicationApprovalAttestation? GetLatestDecision(
        StoryWorkspace workspace,
        PublicationSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ValidateSnapshotBinding(snapshot);
        return workspace.PublicationApprovalAttestations
            .LastOrDefault(item =>
                item.PublishedEditionId == snapshot.Source.PublishedEditionId &&
                string.Equals(item.PublishedEditionContentSha256,
                    snapshot.Source.PublishedEditionContentSha256, StringComparison.OrdinalIgnoreCase) &&
                item.PublicationSnapshotId == snapshot.Id &&
                string.Equals(item.PublicationSnapshotContentSha256,
                    snapshot.ContentSha256, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Serializes the current workspace decision for this candidate. A later rejection therefore
    /// supersedes an earlier approval rather than leaving an old approval usable through this path.
    /// </summary>
    public static string SerializeApprovedHandoff(
        StoryWorkspace workspace,
        PublicationSnapshot snapshot)
    {
        var latest = GetLatestDecision(workspace, snapshot)
            ?? throw new InvalidDataException("This publication candidate has no recorded author decision.");
        if (latest.Decision != PublicationApprovalDecision.Approved)
            throw new InvalidDataException("The latest workspace decision does not approve this publication candidate.");
        return SerializeApprovedHandoff(snapshot, latest);
    }

    /// <summary>
    /// Serializes a handoff only when its approval attestation says Approved and still matches
    /// the exact snapshot identity and content digest.
    /// </summary>
    public static string SerializeApprovedHandoff(
        PublicationSnapshot snapshot,
        PublicationApprovalAttestation attestation)
    {
        ValidateAttestation(snapshot, attestation);
        if (attestation.Decision != PublicationApprovalDecision.Approved)
            throw new InvalidDataException("A rejected publication candidate cannot be serialized as an approved handoff.");

        // Reuse the snapshot's canonical validator and digest calculation.
        _ = PublicationSnapshotExporter.Serialize(snapshot);
        return JsonSerializer.Serialize(new ApprovedPublicationHandoff
        {
            SchemaVersion = 1,
            Snapshot = snapshot,
            Approval = attestation
        }, JsonOptions);
    }

    /// <summary>Reads an approved handoff and fails closed on any snapshot or attestation mismatch.</summary>
    public static ApprovedPublicationHandoff DeserializeApprovedHandoff(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var handoff = JsonSerializer.Deserialize<ApprovedPublicationHandoff>(json, JsonOptions)
            ?? throw new InvalidDataException("Approved publication handoff is empty.");
        if (handoff.SchemaVersion != 1 || handoff.Snapshot is null || handoff.Approval is null)
            throw new InvalidDataException("Approved publication handoff is incomplete or uses an unsupported schema.");

        _ = PublicationSnapshotExporter.Serialize(handoff.Snapshot);
        ValidateAttestation(handoff.Snapshot, handoff.Approval);
        if (handoff.Approval.Decision != PublicationApprovalDecision.Approved)
            throw new InvalidDataException("Publication handoff does not contain an Approved decision.");
        return handoff;
    }

    private static void ValidateSnapshotBinding(PublicationSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _ = PublicationSnapshotExporter.Serialize(snapshot);
        if (snapshot.Source.PublishedEditionId is null ||
            string.IsNullOrWhiteSpace(snapshot.Source.PublishedEditionContentSha256))
            throw new InvalidDataException("Author approval requires a snapshot bound to a frozen published edition.");
    }

    private static void ValidateAttestation(
        PublicationSnapshot snapshot,
        PublicationApprovalAttestation attestation)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(attestation);
        ValidateSnapshotBinding(snapshot);
        if (attestation.SchemaVersion != 1 ||
            attestation.Id == Guid.Empty ||
            attestation.PublishedEditionId != snapshot.Source.PublishedEditionId ||
            !string.Equals(attestation.PublishedEditionContentSha256,
                snapshot.Source.PublishedEditionContentSha256, StringComparison.OrdinalIgnoreCase) ||
            attestation.PublicationSnapshotId != snapshot.Id ||
            !string.Equals(attestation.PublicationSnapshotContentSha256,
                snapshot.ContentSha256, StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(attestation.Approver) ||
            attestation.DecidedAtUtc == default ||
            attestation.DecidedAtUtc.Offset != TimeSpan.Zero ||
            attestation.Decision is not (PublicationApprovalDecision.Approved or PublicationApprovalDecision.Rejected))
            throw new InvalidDataException("Publication approval attestation does not validly bind this exact snapshot and edition.");
    }
}

/// <summary>A transport envelope containing a frozen publication snapshot and its separate decision.</summary>
public sealed record ApprovedPublicationHandoff
{
    public int SchemaVersion { get; init; } = 1;
    public PublicationSnapshot Snapshot { get; init; } = new();
    public PublicationApprovalAttestation Approval { get; init; } = new();
}
