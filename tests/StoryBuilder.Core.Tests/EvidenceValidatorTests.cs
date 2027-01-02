using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class EvidenceValidatorTests
{
    [Fact]
    public void ValidatorReportsDanglingEvidenceReferencesAndCrossRevisionLocators()
    {
        var workspace = new StoryWorkspace();
        var artifact = new SourceArtifactRecord
        {
            Title = "Captured source",
            CanonicalUri = "https://example.invalid/source"
        };
        Add(workspace, "_sourceArtifacts", artifact);

        var firstRevision = new SourceArtifactRevision
        {
            ArtifactId = artifact.Id,
            RevisionNumber = 1,
            Sha256 = new string('a', 64)
        };
        var secondRevision = new SourceArtifactRevision
        {
            ArtifactId = artifact.Id,
            RevisionNumber = 2,
            Sha256 = new string('b', 64)
        };
        Add(workspace, "_sourceArtifactRevisions", firstRevision);
        Add(workspace, "_sourceArtifactRevisions", secondRevision);

        var locator = new SourceLocator
        {
            ArtifactRevisionId = firstRevision.Id,
            Kind = SourceLocatorKind.DocumentPage,
            PageNumber = 1
        };
        Add(workspace, "_sourceLocators", locator);
        var assertion = new SourceAssertion
        {
            ArtifactRevisionId = secondRevision.Id,
            SourceLocatorId = locator.Id,
            AssertedBy = "Document",
            Text = "A visible statement."
        };
        Add(workspace, "_sourceAssertions", assertion);

        var missingArtifactRevision = new SourceArtifactRevision
        {
            ArtifactId = Guid.NewGuid(),
            Sha256 = new string('c', 64)
        };
        Add(workspace, "_sourceArtifactRevisions", missingArtifactRevision);
        var missingLocator = new SourceLocator { ArtifactRevisionId = Guid.NewGuid() };
        Add(workspace, "_sourceLocators", missingLocator);
        Add(workspace, "_sourceRedactions", new SourceRedactionAnnotation
        {
            SourceLocatorId = Guid.NewGuid(),
            VisibleMarker = "[REDACTED]"
        });
        Add(workspace, "_sourceAssertions", new SourceAssertion
        {
            ArtifactRevisionId = Guid.NewGuid(),
            SourceLocatorId = Guid.NewGuid(),
            AssertedBy = "Unknown source",
            Text = "Unlinked statement."
        });

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.OwnerId == missingArtifactRevision.Id &&
            issue.Relationship == "source artifact");
        Assert.Contains(issues, issue => issue.OwnerId == missingLocator.Id &&
            issue.Relationship == "artifact revision");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(SourceRedactionAnnotation) &&
            issue.Relationship == "source locator");
        Assert.Contains(issues, issue => issue.OwnerId == assertion.Id &&
            issue.Relationship == "exact revision locator");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(SourceAssertion) &&
            issue.Relationship == "artifact revision");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(SourceAssertion) &&
            issue.Relationship == "source locator");
        Assert.Equal(2, workspace.SourceArtifactRevisions.Count(item => item.ArtifactId == artifact.Id));
    }

    [Fact]
    public void ValidatorReportsInvalidEvidenceRangesAndRevisionMetadata()
    {
        var workspace = new StoryWorkspace();
        var artifact = new SourceArtifactRecord
        {
            Title = "Captured source",
            CanonicalUri = "https://example.invalid/source"
        };
        Add(workspace, "_sourceArtifacts", artifact);

        var invalidRevision = new SourceArtifactRevision
        {
            ArtifactId = artifact.Id,
            RevisionNumber = 0,
            Sha256 = "not-a-sha256",
            ByteLength = -1,
            MediaType = " ",
            CapturedAtUtc = default
        };
        Add(workspace, "_sourceArtifactRevisions", invalidRevision);
        Add(workspace, "_sourceArtifactRevisions", invalidRevision with { Id = Guid.NewGuid(), RevisionNumber = 0 });

        var locator = new SourceLocator
        {
            ArtifactRevisionId = invalidRevision.Id,
            Kind = (SourceLocatorKind)999,
            PageNumber = 0,
            StartLine = 9,
            EndLine = 3,
            StartMilliseconds = 500,
            EndMilliseconds = 100,
            StartByte = 80,
            EndByteExclusive = 20
        };
        Add(workspace, "_sourceLocators", locator);

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.OwnerType == nameof(SourceArtifactRevision) &&
            issue.Relationship == "revision metadata");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(SourceArtifactRevision) &&
            issue.Relationship == "duplicate revision number");
        Assert.Contains(issues, issue => issue.OwnerId == locator.Id &&
            issue.Relationship == "locator range");
    }

    [Fact]
    public void ValidatorRequiresReviewSupersessionToBeExistingSameSubjectAndUnambiguous()
    {
        var workspace = new StoryWorkspace();
        var firstArtifact = new SourceArtifactRecord
        {
            Title = "First source",
            CanonicalUri = "https://example.invalid/first"
        };
        var secondArtifact = new SourceArtifactRecord
        {
            Title = "Second source",
            CanonicalUri = "https://example.invalid/second"
        };
        Add(workspace, "_sourceArtifacts", firstArtifact);
        Add(workspace, "_sourceArtifacts", secondArtifact);

        var original = new EvidenceReviewEntry
        {
            SubjectRecordId = firstArtifact.Id,
            SubjectRecordType = nameof(SourceArtifactRecord),
            Reviewer = "Reviewer",
            Rationale = "Initial review."
        };
        var successorA = new EvidenceReviewEntry
        {
            SubjectRecordId = firstArtifact.Id,
            SubjectRecordType = nameof(SourceArtifactRecord),
            Reviewer = "Reviewer A",
            Rationale = "Correction A.",
            SupersedesReviewEntryId = original.Id
        };
        var successorB = successorA with { Id = Guid.NewGuid(), Reviewer = "Reviewer B", Rationale = "Correction B." };
        var crossSubject = successorA with
        {
            Id = Guid.NewGuid(),
            SubjectRecordId = secondArtifact.Id,
            Rationale = "Must not supersede another subject's review."
        };
        var missingPrior = successorA with
        {
            Id = Guid.NewGuid(),
            SupersedesReviewEntryId = Guid.NewGuid(),
            Rationale = "Missing predecessor."
        };
        Add(workspace, "_evidenceReviewEntries", original);
        Add(workspace, "_evidenceReviewEntries", successorA);
        Add(workspace, "_evidenceReviewEntries", successorB);
        Add(workspace, "_evidenceReviewEntries", crossSubject);
        Add(workspace, "_evidenceReviewEntries", missingPrior);

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue => issue.OwnerId == crossSubject.Id &&
            issue.Relationship == "review supersession ownership");
        Assert.Contains(issues, issue => issue.OwnerId == missingPrior.Id &&
            issue.Relationship == "superseded review entry");
        Assert.Contains(issues, issue => issue.Relationship == "multiple superseding reviews" &&
            issue.MissingTargetId == original.Id);
    }

    private static void Add<T>(StoryWorkspace workspace, string fieldName, T record)
    {
        var field = typeof(StoryWorkspace).GetField(
            fieldName,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Workspace storage field '{fieldName}' was not found.");
        ((List<T>)field.GetValue(workspace)!).Add(record);
    }
}
