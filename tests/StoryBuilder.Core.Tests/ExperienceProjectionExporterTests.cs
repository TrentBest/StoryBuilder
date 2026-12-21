using System.Text.Json;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class ExperienceProjectionExporterTests
{
    [Fact]
    public void SameCanonicalStoryCanBeProjectedToDifferentMediumsAndHostsWithoutCopyingCanon()
    {
        var workspace = new StoryWorkspace();
        var story = new StoryPremise { Title = "The Archive" };
        workspace.AddPremise(story);

        var storyReference = new ExperienceContentReference
        {
            Kind = ExperienceContentReferenceKind.Story,
            TargetId = story.Id,
            Sequence = 1,
            Attribution = "StoryBuilder author"
        };
        var experience = new ExperienceContainerRecord
        {
            Name = "Archive of Becoming",
            ContentReferences = [storyReference]
        };
        var child = new ExperienceContainerRecord
        {
            Name = "Story Forge",
            ParentExperienceId = experience.Id,
            Sequence = 1
        };
        workspace.AddExperienceContainer(experience);
        workspace.AddExperienceContainer(child);

        var book = ExperienceProjectionExporter.Export(
            workspace, experience.Id, "text", "ReaderApp", "book");
        var game = ExperienceProjectionExporter.Export(
            workspace, experience.Id, "interactive-game", "AnyApp", "immersive");

        Assert.Equal(experience.Id, book.ExperienceId);
        Assert.Equal(experience.RevisionId, game.ExperienceRevisionId);
        Assert.Equal("text", book.Medium);
        Assert.Equal("ReaderApp", book.Host);
        Assert.Equal("interactive-game", game.Medium);
        Assert.Equal("AnyApp", game.Host);
        var bookReference = Assert.Single(book.Content);
        var gameReference = Assert.Single(game.Content);
        Assert.Equal(story.Id, bookReference.TargetId);
        Assert.Equal(bookReference.TargetId, gameReference.TargetId);
        Assert.Equal(storyReference.Id, bookReference.ReferenceId);
        Assert.Equal(bookReference.ReferenceId, gameReference.ReferenceId);
        Assert.Equal(child.Id, Assert.Single(book.Children).ExperienceId);
        Assert.Equal(child.RevisionId, Assert.Single(game.Children).RevisionId);
        Assert.Single(workspace.Premises);
        Assert.Same(story, Assert.Single(workspace.Premises));
    }

    [Fact]
    public void VersionedArtifactSerializesSchemaAndCanonicalReferencesWithoutCopyingStory()
    {
        var workspace = new StoryWorkspace();
        var story = new StoryPremise { Title = "One Canon" };
        workspace.AddPremise(story);
        var experience = new ExperienceContainerRecord
        {
            Name = "A Shared Journey",
            ContentReferences =
            [
                new ExperienceContentReference
                {
                    Kind = ExperienceContentReferenceKind.Story,
                    TargetId = story.Id,
                    Sequence = 4,
                    Attribution = "Author"
                }
            ]
        };
        workspace.AddExperienceContainer(experience);

        var artifact = ExperienceProjectionExporter.ExportArtifact(
            workspace, experience.Id, "interactive-world", "AnyApp", "immersive");
        var json = ExperienceProjectionExporter.SerializeArtifact(artifact);

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Assert.Equal(
            ExperienceProjectionArtifact.CurrentSchema,
            root.GetProperty("schema").GetString());
        var projection = root.GetProperty("projection");
        Assert.Equal(workspace.Id, projection.GetProperty("workspaceId").GetGuid());
        Assert.Equal(experience.Id, projection.GetProperty("experienceId").GetGuid());
        Assert.Equal("AnyApp", projection.GetProperty("host").GetString());
        var reference = Assert.Single(projection.GetProperty("content").EnumerateArray());
        Assert.Equal("story", reference.GetProperty("kind").GetString());
        Assert.Equal(story.Id, reference.GetProperty("targetId").GetGuid());
        Assert.False(projection.TryGetProperty("story", out _));
        Assert.Single(workspace.Premises);
    }

    [Fact]
    public void ArtifactSerializerRejectsUnknownSchemaVersion()
    {
        var artifact = new ExperienceProjectionArtifact
        {
            Schema = "storybuilder.experience-projection.v2"
        };

        Assert.Throws<ArgumentException>(() =>
            ExperienceProjectionExporter.SerializeArtifact(artifact));
    }

    [Fact]
    public void ProjectionRejectsUnknownExperienceAndInvalidWorkspace()
    {
        var workspace = new StoryWorkspace();
        Assert.Throws<KeyNotFoundException>(() => ExperienceProjectionExporter.Export(
            workspace, Guid.NewGuid(), "text", "ReaderApp", "book"));

        var dangling = new ExperienceContainerRecord
        {
            ContentReferences =
            [
                new ExperienceContentReference
                {
                    Kind = ExperienceContentReferenceKind.Scene,
                    TargetId = Guid.NewGuid()
                }
            ]
        };
        workspace.AddExperienceContainer(dangling);
        Assert.Throws<InvalidOperationException>(() => ExperienceProjectionExporter.Export(
            workspace, dangling.Id, "text", "ReaderApp", "book"));
    }
}
