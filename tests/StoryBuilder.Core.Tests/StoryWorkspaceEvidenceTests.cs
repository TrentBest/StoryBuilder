using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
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

    [Fact]
    public void InvestigativeEntityAliasRequiresAnEntityAndSourceAssertionAndDoesNotResolveIdentity()
    {
        var workspace = new StoryWorkspace();
        var artifact = new SourceArtifactRecord { Title = "Record", CanonicalUri = "https://example.invalid/record" };
        workspace.AddSourceArtifact(artifact);
        var revision = new SourceArtifactRevision { ArtifactId = artifact.Id, Sha256 = new string('a', 64) };
        workspace.AddSourceArtifactRevision(revision);
        var locator = new SourceLocator { ArtifactRevisionId = revision.Id, Kind = SourceLocatorKind.DocumentPage, PageNumber = 1 };
        workspace.AddSourceLocator(locator);
        var assertion = new SourceAssertion
        {
            ArtifactRevisionId = revision.Id,
            SourceLocatorId = locator.Id,
            AssertedBy = "Document",
            Text = "The source uses an alternate label."
        };
        workspace.AddSourceAssertion(assertion);
        var entity = new InvestigativeEntity { Kind = InvestigativeEntityKind.Person, DisplayName = "Person A" };

        Assert.Throws<KeyNotFoundException>(() => workspace.AddInvestigativeEntityAlias(new InvestigativeEntityAlias
        {
            EntityId = entity.Id,
            SourceAssertionId = assertion.Id,
            Value = "P. A."
        }));

        workspace.AddInvestigativeEntity(entity);
        var alias = new InvestigativeEntityAlias
        {
            EntityId = entity.Id,
            SourceAssertionId = assertion.Id,
            Value = "P. A."
        };
        workspace.AddInvestigativeEntityAlias(alias);

        Assert.Equal(entity.Id, Assert.Single(workspace.InvestigativeEntities).Id);
        Assert.Equal(assertion.Id, Assert.Single(workspace.InvestigativeEntityAliases).SourceAssertionId);
        Assert.Equal(EvidenceReviewState.Unreviewed, workspace.InvestigativeEntityAliases[0].ReviewState);
        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }
}
