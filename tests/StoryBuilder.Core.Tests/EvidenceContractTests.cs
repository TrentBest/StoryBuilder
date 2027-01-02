using StoryBuilder.Core.Models;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class EvidenceContractTests
{
    [Fact]
    public void SourceAssertionIsAttributedToAnExactRevisionLocatorAndIsNotAnInvestigativeClaim()
    {
        var artifact = new SourceArtifactRecord
        {
            Title = "Released record",
            IntakeKind = EvidenceIntakeKind.OfficialPublication,
            IssuingAuthority = "Publishing authority",
            CanonicalUri = "https://example.invalid/record",
            ReviewState = EvidenceReviewState.Unreviewed
        };
        var revision = new SourceArtifactRevision
        {
            ArtifactId = artifact.Id,
            RevisionNumber = 1,
            Sha256 = new string('a', 64),
            ByteLength = 1024
        };
        var locator = new SourceLocator
        {
            ArtifactRevisionId = revision.Id,
            Kind = SourceLocatorKind.PageLineRange,
            PageNumber = 4,
            StartLine = 12,
            EndLine = 15
        };
        var assertion = new SourceAssertion
        {
            ArtifactRevisionId = revision.Id,
            SourceLocatorId = locator.Id,
            AssertedBy = "The document",
            Text = "The document contains this statement.",
            ReviewState = EvidenceReviewState.Unreviewed
        };

        Assert.Equal(artifact.Id, revision.ArtifactId);
        Assert.Equal(revision.Id, locator.ArtifactRevisionId);
        Assert.Equal(revision.Id, assertion.ArtifactRevisionId);
        Assert.Equal(locator.Id, assertion.SourceLocatorId);
        Assert.Equal(EvidenceReviewState.Unreviewed, assertion.ReviewState);
        Assert.NotEqual(assertion.Id, artifact.Id);
    }

    [Fact]
    public void RedactionAnnotationStoresOnlyVisibleExtentAndNeverAHiddenValue()
    {
        var annotation = new SourceRedactionAnnotation
        {
            SourceLocatorId = Guid.NewGuid(),
            VisibleStartOffset = 18,
            VisibleLength = 10,
            VisibleMarker = "[REDACTED]"
        };

        Assert.Equal(18, annotation.VisibleStartOffset);
        Assert.Equal(10, annotation.VisibleLength);
        Assert.Equal("[REDACTED]", annotation.VisibleMarker);
    }

    [Fact]
    public void UserSubmittedMaterialStartsUnreviewedAndReviewHistoryIsAppendable()
    {
        var artifact = new SourceArtifactRecord
        {
            IntakeKind = EvidenceIntakeKind.UserSubmission,
            ReviewState = EvidenceReviewState.Unreviewed,
            Attribution = "Submitted by a user"
        };
        var review = new EvidenceReviewEntry
        {
            SubjectRecordId = artifact.Id,
            SubjectRecordType = nameof(SourceArtifactRecord),
            Decision = EvidenceReviewDecision.AuthenticityUnresolved,
            Reviewer = "Reviewer",
            Rationale = "Authenticity has not yet been established."
        };

        Assert.Equal(EvidenceReviewState.Unreviewed, artifact.ReviewState);
        Assert.Equal(artifact.Id, review.SubjectRecordId);
        Assert.Equal(EvidenceReviewDecision.AuthenticityUnresolved, review.Decision);
        Assert.Null(review.SupersedesReviewEntryId);
    }

    [Fact]
    public void InvestigativeClaimLinksSupportingAndContradictingAssertionsWithoutPromotingThem()
    {
        var workspace = new StoryWorkspace();
        var artifact = new SourceArtifactRecord { Title = "Unreviewed submission", IntakeKind = EvidenceIntakeKind.UserSubmission };
        workspace.AddSourceArtifact(artifact);
        var revision = new SourceArtifactRevision { ArtifactId = artifact.Id, Sha256 = new string('b', 64) };
        workspace.AddSourceArtifactRevision(revision);
        var locator = new SourceLocator { ArtifactRevisionId = revision.Id, Kind = SourceLocatorKind.DocumentPage, PageNumber = 1 };
        workspace.AddSourceLocator(locator);
        var supporting = new SourceAssertion { ArtifactRevisionId = revision.Id, SourceLocatorId = locator.Id, Text = "A source statement." };
        var contradicting = new SourceAssertion { ArtifactRevisionId = revision.Id, SourceLocatorId = locator.Id, Text = "A conflicting source statement." };
        workspace.AddSourceAssertion(supporting);
        workspace.AddSourceAssertion(contradicting);

        var claim = new InvestigativeClaim
        {
            Statement = "A proposition requiring review.",
            SupportingAssertionIds = [supporting.Id],
            ContradictingAssertionIds = [contradicting.Id]
        };
        workspace.AddInvestigativeClaim(claim);

        Assert.Equal(InvestigativeClaimState.Draft, workspace.InvestigativeClaims.Single().State);
        Assert.Equal(EvidenceReviewState.Unreviewed, workspace.SourceAssertions[0].ReviewState);
        Assert.Equal(EvidenceReviewState.Unreviewed, workspace.SourceAssertions[1].ReviewState);
    }

    [Fact]
    public void InvestigativeClaimRejectsMissingOrDoubleClassifiedAssertions()
    {
        var workspace = new StoryWorkspace();
        var missing = Guid.NewGuid();
        Assert.Throws<KeyNotFoundException>(() => workspace.AddInvestigativeClaim(new InvestigativeClaim
        {
            Statement = "Unlinked proposition.", SupportingAssertionIds = [missing]
        }));
        Assert.Throws<ArgumentException>(() => workspace.AddInvestigativeClaim(new InvestigativeClaim
        {
            Statement = "Ambiguous proposition.", SupportingAssertionIds = [missing], ContradictingAssertionIds = [missing]
        }));
    }
}
