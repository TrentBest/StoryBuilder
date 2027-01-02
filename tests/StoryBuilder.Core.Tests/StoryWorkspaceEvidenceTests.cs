using StoryBuilder.Core.Models;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class StoryWorkspaceEvidenceTests
{
    [Fact]
    public void WorkspaceOwnsEvidenceRecordsInDependencyOrder()
    {
        var workspace = new StoryWorkspace();
        var artifact = new SourceArtifactRecord { Title = "Public record", CanonicalUri = "https://example.invalid/source" };
        var revision = new SourceArtifactRevision { ArtifactId = artifact.Id, RevisionNumber = 1, Sha256 = new string('b', 64), ByteLength = 42 };
        var locator = new SourceLocator { ArtifactRevisionId = revision.Id, Kind = SourceLocatorKind.DocumentPage, PageNumber = 2 };
        var assertion = new SourceAssertion { ArtifactRevisionId = revision.Id, SourceLocatorId = locator.Id, Text = "Visible statement" };
        var redaction = new SourceRedactionAnnotation { SourceLocatorId = locator.Id, VisibleStartOffset = 7, VisibleLength = 10 };
        var review = new EvidenceReviewEntry { SubjectRecordId = assertion.Id, SubjectRecordType = nameof(SourceAssertion), Decision = EvidenceReviewDecision.ContextUnresolved, Reviewer = "Reviewer", Rationale = "Context requires review." };

        workspace.AddSourceArtifact(artifact);
        workspace.AddSourceArtifactRevision(revision);
        workspace.AddSourceLocator(locator);
        workspace.AddSourceAssertion(assertion);
        workspace.AddSourceRedaction(redaction);
        workspace.AppendEvidenceReviewEntry(review);

        Assert.Single(workspace.SourceArtifacts);
        Assert.Single(workspace.SourceArtifactRevisions);
        Assert.Single(workspace.SourceLocators);
        Assert.Single(workspace.SourceAssertions);
        Assert.Single(workspace.SourceRedactions);
        Assert.Single(workspace.EvidenceReviewEntries);
    }

    [Fact]
    public void AssertionCannotPointToLocatorFromAnotherRevision()
    {
        var workspace = new StoryWorkspace();
        var artifact = new SourceArtifactRecord();
        workspace.AddSourceArtifact(artifact);
        var first = new SourceArtifactRevision { ArtifactId = artifact.Id, RevisionNumber = 1, Sha256 = new string('a', 64) };
        var second = new SourceArtifactRevision { ArtifactId = artifact.Id, RevisionNumber = 2, Sha256 = new string('c', 64) };
        workspace.AddSourceArtifactRevision(first);
        workspace.AddSourceArtifactRevision(second);
        var locator = new SourceLocator { ArtifactRevisionId = first.Id, Kind = SourceLocatorKind.Other };
        workspace.AddSourceLocator(locator);

        var assertion = new SourceAssertion { ArtifactRevisionId = second.Id, SourceLocatorId = locator.Id, Text = "Mismatched locator" };
        Assert.Throws<KeyNotFoundException>(() => workspace.AddSourceAssertion(assertion));
    }

    [Fact]
    public void RevisionNumbersMustBeUniquePerArtifact()
    {
        var workspace = new StoryWorkspace();
        var artifact = new SourceArtifactRecord();
        workspace.AddSourceArtifact(artifact);
        workspace.AddSourceArtifactRevision(new SourceArtifactRevision { ArtifactId = artifact.Id, RevisionNumber = 1, Sha256 = new string('d', 64) });

        Assert.Throws<InvalidOperationException>(() => workspace.AddSourceArtifactRevision(
            new SourceArtifactRevision { ArtifactId = artifact.Id, RevisionNumber = 1, Sha256 = new string('e', 64) }));
    }
}