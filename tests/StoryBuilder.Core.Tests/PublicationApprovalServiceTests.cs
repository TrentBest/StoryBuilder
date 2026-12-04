using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class PublicationApprovalServiceTests
{
    private const string SourceManifestBlobSha = "685d275782b76a4c5bdd30d6ae69baeaea919993";

    [Fact]
    public void Approved_handoff_round_trips_and_binds_exact_snapshot_and_edition()
    {
        var snapshot = CreateEditionBoundSnapshot(out _);
        var attestation = PublicationApprovalService.RecordDecision(
            snapshot, "Author", PublicationApprovalDecision.Approved,
            DateTimeOffset.Parse("2026-12-04T02:00:00Z"));

        var json = PublicationApprovalService.SerializeApprovedHandoff(snapshot, attestation);
        var restored = PublicationApprovalService.DeserializeApprovedHandoff(json);

        Assert.Equal(snapshot.Id, restored.Snapshot.Id);
        Assert.Equal(snapshot.ContentSha256, restored.Approval.PublicationSnapshotContentSha256);
        Assert.Equal(snapshot.Source.PublishedEditionId, restored.Approval.PublishedEditionId);
        Assert.Equal(PublicationApprovalDecision.Approved, restored.Approval.Decision);
    }

    [Fact]
    public void Rejected_candidate_cannot_be_serialized_as_an_approved_handoff()
    {
        var snapshot = CreateEditionBoundSnapshot(out _);
        var attestation = PublicationApprovalService.RecordDecision(
            snapshot, "Author", PublicationApprovalDecision.Rejected,
            DateTimeOffset.Parse("2026-12-04T02:00:00Z"), "Needs revision.");

        Assert.Throws<InvalidDataException>(() =>
            PublicationApprovalService.SerializeApprovedHandoff(snapshot, attestation));
    }

    [Fact]
    public void Attestation_cannot_be_reused_for_a_different_snapshot()
    {
        var snapshot = CreateEditionBoundSnapshot(out _);
        var attestation = PublicationApprovalService.RecordDecision(
            snapshot, "Author", PublicationApprovalDecision.Approved,
            DateTimeOffset.Parse("2026-12-04T02:00:00Z"));
        var changedSnapshot = snapshot with { Id = Guid.NewGuid() };

        Assert.Throws<InvalidDataException>(() =>
            PublicationApprovalService.SerializeApprovedHandoff(changedSnapshot, attestation));
    }

    [Fact]
    public void Record_decision_appends_attestation_to_the_owning_workspace()
    {
        var snapshot = CreateEditionBoundSnapshot(out var workspace);

        var attestation = PublicationApprovalService.RecordDecisionAndAppend(
            workspace, snapshot, "Author", PublicationApprovalDecision.Approved,
            DateTimeOffset.Parse("2026-12-04T02:00:00Z"));

        var persisted = Assert.Single(workspace.PublicationApprovalAttestations);
        Assert.Equal(attestation.Id, persisted.Id);
        Assert.Equal(snapshot.Id, persisted.PublicationSnapshotId);
        Assert.Equal(snapshot.ContentSha256, persisted.PublicationSnapshotContentSha256);

        var handoff = PublicationApprovalService.DeserializeApprovedHandoff(
            PublicationApprovalService.SerializeApprovedHandoff(workspace, snapshot));
        Assert.Equal(snapshot.Id, handoff.Snapshot.Id);
        Assert.Equal(attestation.Id, handoff.Approval.Id);
    }

    [Fact]
    public void Later_rejection_supersedes_an_earlier_workspace_approval()
    {
        var snapshot = CreateEditionBoundSnapshot(out var workspace);
        PublicationApprovalService.RecordDecisionAndAppend(
            workspace, snapshot, "Author",
            PublicationApprovalDecision.Approved,
            DateTimeOffset.Parse("2026-12-04T02:00:00Z"));
        PublicationApprovalService.RecordDecisionAndAppend(
            workspace, snapshot, "Author",
            PublicationApprovalDecision.Rejected,
            DateTimeOffset.Parse("2026-12-04T02:01:00Z"),
            "Review found a required correction.");

        var latest = PublicationApprovalService.GetLatestDecision(workspace, snapshot);
        Assert.NotNull(latest);
        Assert.Equal(PublicationApprovalDecision.Rejected, latest.Decision);
        Assert.Throws<InvalidDataException>(() =>
            PublicationApprovalService.SerializeApprovedHandoff(workspace, snapshot));
    }

    [Fact]
    public void Workspace_handoff_requires_a_recorded_decision()
    {
        var snapshot = CreateEditionBoundSnapshot(out var workspace);

        Assert.Null(PublicationApprovalService.GetLatestDecision(workspace, snapshot));
        Assert.Throws<InvalidDataException>(() =>
            PublicationApprovalService.SerializeApprovedHandoff(workspace, snapshot));
    }

    private static PublicationSnapshot CreateEditionBoundSnapshot(out StoryWorkspace workspace)
    {
        var session = new StoryBuilderSession("Approval test");
        var manuscript = session.CreateManuscript("Approval test", author: "Author");
        manuscript = session.AddManuscriptSection(
            manuscript.Id, ManuscriptSectionKind.FrontMatter, "Opening");
        var section = manuscript.Sections.Single();
        session.UpdateManuscriptSection(manuscript.Id, section.Id, "Opening", "A frozen opening.");
        manuscript = session.Workspace.Manuscripts.Single(item => item.Id == manuscript.Id);

        var rendered = new BookProductRenderer().Render(session.Workspace, manuscript.Id);
        var edition = new PublishedBookEdition
        {
            ManuscriptId = manuscript.Id,
            Title = rendered.Title,
            Subtitle = rendered.Subtitle,
            Author = rendered.Author,
            Markdown = rendered.Markdown,
            ContentSha256 = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(rendered.Markdown)))
                .ToLowerInvariant(),
            PublishedAtUtc = DateTimeOffset.Parse("2026-12-04T01:00:00Z"),
            SourceUpdatedAtUtc = manuscript.UpdatedAtUtc,
            SectionIds = manuscript.Sections.OrderBy(item => item.Sequence).Select(item => item.Id).ToArray()
        };
        session.Workspace.AddPublishedEdition(edition);

        workspace = session.Workspace;
        return PublicationSnapshotExporter.Export(
            session,
            edition,
            "manifest.json",
            SourceManifestBlobSha,
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["opening"] = section.Id });
    }
}
