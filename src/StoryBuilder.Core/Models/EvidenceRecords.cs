namespace StoryBuilder.Core.Models;

/// <summary>
/// Canonical evidence-intake vocabulary. These records describe provenance, not findings
/// about the truth of a document or the conduct of a person.
/// </summary>
public enum EvidenceIntakeKind
{
    OfficialPublication,
    UserSubmission,
    ThirdPartyArchive,
    DirectObservation,
    Other
}

public enum EvidenceReviewState
{
    Unreviewed,
    InReview,
    Reviewed,
    Rejected,
    Superseded
}

public enum SourceLocatorKind
{
    DocumentPage,
    PageLineRange,
    Paragraph,
    TimestampRange,
    ByteRange,
    Other
}

public enum SourceAssertionKind
{
    DocumentText,
    QuotedSpeech,
    Transcript,
    Metadata,
    ExtractedText,
    Other
}

public enum InvestigativeEntityKind
{
    Person, Organization, Department, Office, Case, Interview, Event, Document, Other
}

public enum InvestigativeClaimState
{
    Draft,
    UnderReview,
    Unresolved,
    Withdrawn
}

public enum EvidenceReviewDecision
{
    AcceptedAsAccurateTranscription,
    NeedsCorrection,
    AuthenticityUnresolved,
    ContextUnresolved,
    Rejected,
    Superseded
}

/// <summary>
/// Stable identity for an acquired source artifact. Revisions hold the exact captured bytes'
/// digest; a source record or assertion is never itself proof that its contents are true.
/// </summary>
public sealed record SourceArtifactRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; init; } = string.Empty;
    public EvidenceIntakeKind IntakeKind { get; init; } = EvidenceIntakeKind.Other;
    public string IssuingAuthority { get; init; } = string.Empty;
    public string CanonicalUri { get; init; } = string.Empty;
    public DateTimeOffset? PublishedAtUtc { get; init; }
    public DateTimeOffset FirstRetrievedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public EvidenceReviewState ReviewState { get; init; } = EvidenceReviewState.Unreviewed;
    public string Attribution { get; init; } = string.Empty;
}

/// <summary>
/// Append-only captured revision metadata. Sha256 identifies the captured representation;
/// it does not establish authenticity, completeness, or correctness.
/// </summary>
public sealed record SourceArtifactRevision
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ArtifactId { get; init; }
    public int RevisionNumber { get; init; } = 1;
    public string Sha256 { get; init; } = string.Empty;
    public string MediaType { get; init; } = "application/octet-stream";
    public long ByteLength { get; init; }
    public DateTimeOffset CapturedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public string? OriginalFileName { get; init; }
}

/// <summary>
/// Exact, typed location within one captured revision. Unknown precision stays unknown;
/// callers must not manufacture page, line, or timestamp values from surrounding context.
/// </summary>
public sealed record SourceLocator
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ArtifactRevisionId { get; init; }
    public SourceLocatorKind Kind { get; init; } = SourceLocatorKind.Other;
    public int? PageNumber { get; init; }
    public int? StartLine { get; init; }
    public int? EndLine { get; init; }
    public string? ParagraphReference { get; init; }
    public long? StartMilliseconds { get; init; }
    public long? EndMilliseconds { get; init; }
    public long? StartByte { get; init; }
    public long? EndByteExclusive { get; init; }
    public string? LocatorNote { get; init; }
}

/// <summary>
/// A visible redaction annotation. Offsets describe only the visible source span;
/// concealed text is deliberately absent from this model.
/// </summary>
public sealed record SourceRedactionAnnotation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid SourceLocatorId { get; init; }
    public int VisibleStartOffset { get; init; }
    public int VisibleLength { get; init; }
    public string VisibleMarker { get; init; } = "[REDACTED]";
    public string? AnnotationNote { get; init; }
}

/// <summary>
/// An attributed statement made by a source at an exact locator. This is not an
/// investigative conclusion; a separate claim may cite one or more assertions.
/// </summary>
public sealed record SourceAssertion
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ArtifactRevisionId { get; init; }
    public Guid SourceLocatorId { get; init; }
    public SourceAssertionKind Kind { get; init; } = SourceAssertionKind.DocumentText;
    public string AssertedBy { get; init; } = string.Empty;
    public string Text { get; init; } = string.Empty;
    public EvidenceReviewState ReviewState { get; init; } = EvidenceReviewState.Unreviewed;
}

/// <summary>
/// Immutable review-history event. Corrections create a later entry rather than erasing
/// the prior reviewer decision or rewriting the source assertion.
/// </summary>
public sealed record EvidenceReviewEntry
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid SubjectRecordId { get; init; }
    public string SubjectRecordType { get; init; } = string.Empty;
    public EvidenceReviewDecision Decision { get; init; }
    public string Reviewer { get; init; } = string.Empty;
    public DateTimeOffset ReviewedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public string Rationale { get; init; } = string.Empty;
    public Guid? SupersedesReviewEntryId { get; init; }
}


/// <summary>Real-world investigative subject, separate from fictional character and organization records.</summary>
public sealed record InvestigativeEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public InvestigativeEntityKind Kind { get; init; } = InvestigativeEntityKind.Other;
    public string DisplayName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
}

/// <summary>An attributed alternate label; it is not an identity match or merge.</summary>
public sealed record InvestigativeEntityAlias
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EntityId { get; init; }
    public Guid SourceAssertionId { get; init; }
    public string Value { get; init; } = string.Empty;
    public EvidenceReviewState ReviewState { get; init; } = EvidenceReviewState.Unreviewed;
    public DateTimeOffset RecordedAtUtc { get; init; } = DateTimeOffset.UtcNow;
}

/// <summary>
/// A separately authored investigative proposition. Links point only to attributed source
/// assertions; those links do not establish truth, corroboration, identity, or guilt.
/// </summary>
public sealed record InvestigativeClaim
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Statement { get; init; } = string.Empty;
    public InvestigativeClaimState State { get; init; } = InvestigativeClaimState.Draft;
    public List<Guid> SupportingAssertionIds { get; init; } = [];
    public List<Guid> ContradictingAssertionIds { get; init; } = [];
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
}
