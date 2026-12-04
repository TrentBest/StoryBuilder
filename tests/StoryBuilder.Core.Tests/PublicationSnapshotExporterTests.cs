using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class PublicationSnapshotExporterTests
{
    private const string SourceManifestBlobSha = "685d275782b76a4c5bdd30d6ae69baeaea919993";

    [Fact]
    public void Export_freezes_source_order_composition_exact_revision_and_approval()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId,
            fixture.RevisionId,
            VisualAssetReviewDecision.Approved,
            "Author",
            "Approved for publication",
            DateTimeOffset.Parse("2026-11-21T18:00:00Z"));

        var snapshot = PublicationSnapshotExporter.Export(
            fixture.Session,
            fixture.ManuscriptId,
            "experiences/Lenny/CompositionManifest.json",
            SourceManifestBlobSha,
            fixture.SourceIds);

        Assert.Equal(1, snapshot.SchemaVersion);
        Assert.Equal("lenny-page-01", Assert.Single(snapshot.Sections).SourceId);
        Assert.Equal(fixture.SectionId, snapshot.Sections[0].SectionId);
        var composition = snapshot.Sections[0].Composition!;
        Assert.Equal(fixture.RevisionId, composition.VisualAsset.RevisionId);
        Assert.Equal("Author", composition.VisualAsset.Approval.Reviewer);

        var json = PublicationSnapshotExporter.Serialize(snapshot);
        using var document = JsonDocument.Parse(json);
        Assert.Equal(snapshot.ContentSha256, document.RootElement.GetProperty("contentSha256").GetString());
    }

    [Fact]
    public void Export_fails_closed_when_source_manifest_blob_sha_is_not_a_git_blob_sha1()
    {
        var fixture = CreateComposedStory();

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", "source-sha", fixture.SourceIds));
        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", new string('z', 40), fixture.SourceIds));
    }

    [Fact]
    public void Export_fails_closed_when_visual_revision_is_unreviewed()
    {
        var fixture = CreateComposedStory();

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
    }

    [Fact]
    public void Export_uses_the_exact_revision_selected_by_the_page_composition()
    {
        var fixture = CreateComposedStory();
        var secondRevision = new VisualAssetRevision
        {
            RevisionNumber = 2,
            AssetLocation = "visuals/page-01-v2.png",
            MediaType = "image/png",
            ContentSha256 = new string('b', 64)
        };
        fixture.Session.AddVisualAssetRevision(fixture.AssetId, secondRevision);
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");

        var snapshot = PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds);

        Assert.Equal(fixture.RevisionId, snapshot.Sections[0].Composition!.VisualAsset.RevisionId);
    }

    [Fact]
    public void Export_rejects_a_composition_without_an_explicit_visual_revision()
    {
        var fixture = CreateComposedStory();
        var composition = Assert.Single(fixture.Session.Workspace.PageCompositions);
        fixture.Session.Workspace.ReplacePageComposition(composition with { VisualAssetRevisionId = null });
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
    }

    [Fact]
    public void Export_fails_closed_when_latest_review_rejects_the_exact_revision()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author",
            reviewedAtUtc: DateTimeOffset.Parse("2026-11-21T18:00:00Z"));
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Rejected, "Author",
            reviewedAtUtc: DateTimeOffset.Parse("2026-11-21T19:00:00Z"));

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
    }

    [Fact]
    public void Export_fails_closed_when_latest_review_timestamp_is_ambiguous()
    {
        var fixture = CreateComposedStory();
        var reviewedAt = DateTimeOffset.Parse("2026-11-21T18:00:00Z");
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author",
            reviewedAtUtc: reviewedAt);
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Rejected, "Reviewer",
            reviewedAtUtc: reviewedAt);

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
    }

    [Fact]
    public void Deserialize_round_trips_a_valid_publication_snapshot()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author",
            reviewedAtUtc: DateTimeOffset.Parse("2026-11-21T18:00:00Z"));
        var snapshot = PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds);

        var restored = PublicationSnapshotExporter.Deserialize(PublicationSnapshotExporter.Serialize(snapshot));

        Assert.Equal(snapshot.ContentSha256, restored.ContentSha256);
        Assert.Equal(snapshot.Sections[0].Body, restored.Sections[0].Body);
        Assert.Equal(snapshot.Sections[0].Composition!.VisualAsset.RevisionId,
            restored.Sections[0].Composition!.VisualAsset.RevisionId);
    }

    [Fact]
    public void Deserialize_rejects_a_section_body_that_no_longer_matches_its_digest()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author",
            reviewedAtUtc: DateTimeOffset.Parse("2026-11-21T18:00:00Z"));
        var snapshot = PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds);
        var tampered = snapshot with
        {
            Sections = new[] { snapshot.Sections[0] with { Body = "Tampered after publication." } }
        };
        var json = JsonSerializer.Serialize(tampered, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Deserialize(json));
    }

    [Fact]
    public void Serialize_and_deserialize_reject_incomplete_snapshot_objects()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author",
            reviewedAtUtc: DateTimeOffset.Parse("2026-11-21T18:00:00Z"));
        var snapshot = PublicationSnapshotExporter.Export(
            fixture.Session, fixture.ManuscriptId, "manifest.json", SourceManifestBlobSha, fixture.SourceIds);
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Serialize(snapshot with { Source = null! }));
        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Serialize(snapshot with { Manuscript = null! }));
        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Serialize(snapshot with { Sections = null! }));
        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Serialize(snapshot with
        {
            Sections = new[] { snapshot.Sections[0] with { Body = null! } }
        }));
        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Serialize(snapshot with
        {
            Sections = new[]
            {
                snapshot.Sections[0] with
                {
                    Composition = snapshot.Sections[0].Composition! with
                    {
                        VisualAsset = snapshot.Sections[0].Composition!.VisualAsset with { Approval = null! }
                    }
                }
            }
        }));

        var malformedJson = JsonSerializer.Serialize(snapshot with { Source = null! }, jsonOptions);
        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Deserialize(malformedJson));
    }

    [Fact]
    public void Export_uses_source_provenance_from_the_same_manifest_import_result()
    {
        var session = new StoryBuilderSession("Lenny");
        var manuscript = session.CreateManuscript("Lenny");
        manuscript = session.AddManuscriptSection(
            manuscript.Id, ManuscriptSectionKind.FrontMatter, "Dedication");
        var section = manuscript.Sections.Single();
        session.UpdateManuscriptSection(manuscript.Id, section.Id, section.Title, "For the ocean.");
        var import = new CompositionManifestImportResult(
            session,
            "experiences/Lenny/CompositionManifest.json",
            SourceManifestBlobSha,
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["lenny-dedication"] = section.Id });

        var snapshot = PublicationSnapshotExporter.Export(import, manuscript.Id);

        Assert.Equal(import.SourcePath, snapshot.Source.ManifestPath);
        Assert.Equal(import.SourceBlobSha, snapshot.Source.ManifestBlobSha);
        Assert.Equal(section.Id, snapshot.Source.SourceSectionIds["lenny-dedication"]);
        Assert.Equal("lenny-dedication", Assert.Single(snapshot.Sections).SourceId);
    }


    [Fact]
    public void Export_reads_source_identity_map_from_persisted_workspace_provenance()
    {
        var fixture = CreateComposedStory();
        fixture.Session.Workspace.AddCompositionManifestProvenance(new CompositionManifestProvenance
        {
            ManuscriptId = fixture.ManuscriptId,
            SourcePath = "experiences/Lenny/CompositionManifest.json",
            SourceBlobSha = SourceManifestBlobSha,
            SourceSectionIds = new Dictionary<string, Guid>(StringComparer.Ordinal)
            {
                ["lenny-page-01"] = fixture.SectionId
            }
        });
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");

        var snapshot = PublicationSnapshotExporter.Export(fixture.Session, fixture.ManuscriptId);

        Assert.Equal("experiences/Lenny/CompositionManifest.json", snapshot.Source.ManifestPath);
        Assert.Equal(SourceManifestBlobSha, snapshot.Source.ManifestBlobSha);
        Assert.Equal(fixture.SectionId, snapshot.Source.SourceSectionIds["lenny-page-01"]);
        Assert.Equal(fixture.SectionId, Assert.Single(snapshot.Sections).SectionId);
    }

    [Fact]
    public void Export_frozen_edition_reads_source_identity_map_from_persisted_workspace_provenance()
    {
        var fixture = CreateComposedStory();
        fixture.Session.Workspace.AddCompositionManifestProvenance(new CompositionManifestProvenance
        {
            ManuscriptId = fixture.ManuscriptId,
            SourcePath = "experiences/Lenny/CompositionManifest.json",
            SourceBlobSha = SourceManifestBlobSha,
            SourceSectionIds = new Dictionary<string, Guid>(StringComparer.Ordinal)
            {
                ["lenny-page-01"] = fixture.SectionId
            }
        });
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");
        var edition = fixture.Session.PublishManuscript(fixture.ManuscriptId);

        var snapshot = PublicationSnapshotExporter.Export(fixture.Session, edition);

        Assert.Equal(edition.Id, snapshot.Source.PublishedEditionId);
        Assert.Equal(edition.ContentSha256, snapshot.Source.PublishedEditionContentSha256);
        Assert.Equal("experiences/Lenny/CompositionManifest.json", snapshot.Source.ManifestPath);
        Assert.Equal(SourceManifestBlobSha, snapshot.Source.ManifestBlobSha);
        Assert.Equal(fixture.SectionId, snapshot.Source.SourceSectionIds["lenny-page-01"]);
    }

    [Fact]
    public void Export_frozen_edition_fails_closed_without_persisted_manifest_provenance()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");
        var edition = fixture.Session.PublishManuscript(fixture.ManuscriptId);

        Assert.Throws<InvalidDataException>(() =>
            PublicationSnapshotExporter.Export(fixture.Session, edition));
    }

    [Fact]
    public void Export_fails_closed_when_workspace_has_no_manifest_provenance_for_manuscript()
    {
        var fixture = CreateComposedStory();

        Assert.Throws<InvalidDataException>(() =>
            PublicationSnapshotExporter.Export(fixture.Session, fixture.ManuscriptId));
    }

    [Fact]
    public void Export_binds_page_records_to_the_exact_frozen_publication_edition()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");
        var edition = fixture.Session.PublishManuscript(fixture.ManuscriptId);

        var snapshot = PublicationSnapshotExporter.Export(
            fixture.Session, edition, "manifest.json", SourceManifestBlobSha, fixture.SourceIds);

        Assert.Equal(edition.Id, snapshot.Source.PublishedEditionId);
        Assert.Equal(edition.ContentSha256, snapshot.Source.PublishedEditionContentSha256);
        Assert.Equal("A story page.", Assert.Single(snapshot.Sections).Body);
        var restored = PublicationSnapshotExporter.Deserialize(PublicationSnapshotExporter.Serialize(snapshot));
        Assert.Equal(edition.Id, restored.Source.PublishedEditionId);
        Assert.Equal(edition.ContentSha256, restored.Source.PublishedEditionContentSha256);
    }

    [Fact]
    public void Export_rejects_a_manuscript_mutated_after_its_publication_edition()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");
        var edition = fixture.Session.PublishManuscript(fixture.ManuscriptId);
        fixture.Session.UpdateManuscriptSection(
            fixture.ManuscriptId, fixture.SectionId, "Page 01", "Changed after publication.");

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, edition, "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
    }

    [Fact]
    public void Export_rejects_section_text_that_renderer_normalization_would_change()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");
        fixture.Session.UpdateManuscriptSection(
            fixture.ManuscriptId, fixture.SectionId, "Page 01", "  A story page.  ");
        var edition = fixture.Session.PublishManuscript(fixture.ManuscriptId);

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, edition, "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
    }

    [Fact]
    public void Export_rejects_an_edition_from_another_manuscript_or_a_tampered_edition_copy()
    {
        var fixture = CreateComposedStory();
        fixture.Session.ReviewVisualAssetRevision(
            fixture.AssetId, fixture.RevisionId, VisualAssetReviewDecision.Approved, "Author");
        var edition = fixture.Session.PublishManuscript(fixture.ManuscriptId);
        var other = fixture.Session.CreateManuscript("Other manuscript");
        fixture.Session.AddManuscriptSection(other.Id, ManuscriptSectionKind.FrontMatter, "Other");

        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, edition with { Markdown = edition.Markdown + "tampered" },
            "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
        Assert.Throws<InvalidDataException>(() => PublicationSnapshotExporter.Export(
            fixture.Session, edition with { ManuscriptId = other.Id },
            "manifest.json", SourceManifestBlobSha, fixture.SourceIds));
    }

    [Fact]
    public void Export_fails_closed_when_workspace_contains_ambiguous_manifest_provenance()
    {
        var fixture = CreateComposedStory();
        var provenance = new CompositionManifestProvenance
        {
            ManuscriptId = fixture.ManuscriptId,
            SourcePath = "manifest.json",
            SourceBlobSha = SourceManifestBlobSha,
            SourceSectionIds = new Dictionary<string, Guid>(StringComparer.Ordinal)
            {
                ["lenny-page-01"] = fixture.SectionId
            }
        };
        fixture.Session.Workspace.AddCompositionManifestProvenance(provenance);

        var field = typeof(StoryWorkspace).GetField(
            "_compositionManifestProvenance",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        var records = Assert.IsType<List<CompositionManifestProvenance>>(field?.GetValue(fixture.Session.Workspace));
        records.Add(provenance with { Id = Guid.NewGuid() });

        Assert.Throws<InvalidDataException>(() =>
            PublicationSnapshotExporter.Export(fixture.Session, fixture.ManuscriptId));
    }

    private static Fixture CreateComposedStory()
    {
        var session = new StoryBuilderSession("Lenny");
        var manuscript = session.CreateManuscript("Lenny");
        manuscript = session.AddManuscriptSection(
            manuscript.Id, ManuscriptSectionKind.Scene, "Page 01");
        var section = manuscript.Sections.Single();
        session.UpdateManuscriptSection(manuscript.Id, section.Id, section.Title, "A story page.");

        var asset = session.CreateVisualAsset(
            "Page 01 illustration", VisualAssetKind.PageIllustration,
            manuscriptSectionId: section.Id);
        var revision = new VisualAssetRevision
        {
            RevisionNumber = 1,
            AssetLocation = "visuals/page-01.png",
            MediaType = "image/png",
            ContentSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("image"))).ToLowerInvariant()
        };
        session.AddVisualAssetRevision(asset.Id, revision);
        session.Workspace.AddPageComposition(new PageComposition
        {
            ManuscriptSectionId = section.Id,
            VisualAssetId = asset.Id,
            VisualAssetRevisionId = revision.Id,
            Name = "Page 01 composition"
        });

        return new Fixture(
            session,
            manuscript.Id,
            section.Id,
            asset.Id,
            revision.Id,
            new Dictionary<string, Guid>(StringComparer.Ordinal) { ["lenny-page-01"] = section.Id });
    }

    private sealed record Fixture(
        StoryBuilderSession Session,
        Guid ManuscriptId,
        Guid SectionId,
        Guid AssetId,
        Guid RevisionId,
        IReadOnlyDictionary<string, Guid> SourceIds);
}
