using System.Security.Cryptography;
using System.Text;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class StoryWorkspaceExperienceContainerPersistenceTests
{
    [Fact]
    public void FormatTwelveRoundTripsNestedExperienceIdentityRevisionAndOrder()
    {
        var workspace = new StoryWorkspace { Name = "Experience persistence" };
        var root = new ExperienceContainerRecord
        {
            Id = Guid.NewGuid(),
            Name = "Archive",
            Purpose = "Root experience",
            Sequence = 1,
            RevisionId = Guid.NewGuid(),
            RevisionNumber = 1,
            Attribution = "Workshop"
        };
        var child = new ExperienceContainerRecord
        {
            Id = Guid.NewGuid(),
            Name = "Campaign Room",
            Purpose = "A nested experience",
            ParentExperienceId = root.Id,
            Sequence = 2,
            RevisionId = Guid.NewGuid(),
            RevisionNumber = 2,
            SupersedesRevisionId = Guid.NewGuid(),
            Attribution = "StoryBuilder"
        };

        workspace.AddExperienceContainer(root);
        workspace.AddExperienceContainer(child);

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        var payload = output.ToArray();
        Assert.Equal(12, payload[4]);

        using var input = new MemoryBinaryStream(payload);
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredRoot = restored.Workspace.ExperienceContainers[0];
        var restoredChild = restored.Workspace.ExperienceContainers[1];
        Assert.Equal(2, restored.Workspace.ExperienceContainers.Count);
        Assert.Equal(root.Id, restoredRoot.Id);
        Assert.Equal(root.Name, restoredRoot.Name);
        Assert.Equal(root.Purpose, restoredRoot.Purpose);
        Assert.Equal(root.RevisionId, restoredRoot.RevisionId);
        Assert.Equal(root.RevisionNumber, restoredRoot.RevisionNumber);
        Assert.Equal(child.Id, restoredChild.Id);
        Assert.Equal(child.ParentExperienceId, restoredChild.ParentExperienceId);
        Assert.Equal(child.Sequence, restoredChild.Sequence);
        Assert.Equal(child.RevisionId, restoredChild.RevisionId);
        Assert.Equal(child.RevisionNumber, restoredChild.RevisionNumber);
        Assert.Equal(child.SupersedesRevisionId, restoredChild.SupersedesRevisionId);
        Assert.Equal(child.Attribution, restoredChild.Attribution);
    }

    [Fact]
    public void FormatTwelveRoundTripsEveryTypedContentReferenceKindAndSceneRevisionPin()
    {
        var workspace = new StoryWorkspace { Name = "Typed reference persistence" };
        var story = new StoryPremise { Title = "A shared story" };
        var scene = new SceneRecord { Title = "Opening" };
        var campaign = new CampaignRecord { Name = "Campaign" };
        var authoring = new StoryBuilderSession("Typed reference publication");
        var manuscript = authoring.CreateManuscript("Published manuscript");
        var section = authoring.AddManuscriptSection(manuscript.Id, ManuscriptSectionKind.Chapter, "Chapter One");
        authoring.UpdateManuscriptSection(manuscript.Id, section.Sections[0].Id, "Chapter One", "A frozen publication snapshot.");
        var publishedEdition = authoring.PublishManuscript(manuscript.Id);
        var outlet = new PublicationOutlet { Name = "City Gazette" };
        var inWorldContent = "A verified in-world publication snapshot.";
        var inWorldEdition = new InWorldPublicationEdition
        {
            Title = "Gazette edition",
            OutletId = outlet.Id,
            EditionNumber = 1,
            Content = inWorldContent,
            ContentFormat = "text/plain",
            ContentSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(inWorldContent))),
            InWorldPublishedAt = "Station year 12",
            IntendedAudience = "Station residents",
            AccessScope = "Public"
        };
        workspace.AddPremise(story);
        workspace.AddScene(scene);
        workspace.AddCampaign(campaign);
        workspace.AddManuscript(manuscript);
        workspace.AddPublishedEdition(publishedEdition);
        workspace.AddPublicationOutlet(outlet);
        workspace.AddInWorldPublicationEdition(inWorldEdition);

        var references = new[]
        {
            new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Story, TargetId = story.Id, Sequence = 1 },
            new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Scene, TargetId = scene.Id, TargetRevisionId = scene.RevisionId, Sequence = 2 },
            new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Campaign, TargetId = campaign.Id, Sequence = 3 },
            new ExperienceContentReference { Kind = ExperienceContentReferenceKind.PublicationEdition, TargetId = publishedEdition.Id, Sequence = 4 },
            new ExperienceContentReference { Kind = ExperienceContentReferenceKind.PublicationEdition, TargetId = inWorldEdition.Id, Sequence = 5 }
        };
        var experience = new ExperienceContainerRecord { Name = "Multi-medium", ContentReferences = references.ToList() };
        workspace.AddExperienceContainer(experience);

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        using var input = new MemoryBinaryStream(output.ToArray());
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredReferences = Assert.Single(restored.Workspace.ExperienceContainers).ContentReferences;
        Assert.Equal(references.Length, restoredReferences.Count);
        for (var index = 0; index < references.Length; index++)
        {
            Assert.Equal(references[index].Id, restoredReferences[index].Id);
            Assert.Equal(references[index].Kind, restoredReferences[index].Kind);
            Assert.Equal(references[index].TargetId, restoredReferences[index].TargetId);
            Assert.Equal(references[index].TargetRevisionId, restoredReferences[index].TargetRevisionId);
            Assert.Equal(references[index].Sequence, restoredReferences[index].Sequence);
            Assert.Equal(references[index].Attribution, restoredReferences[index].Attribution);
        }
        Assert.Empty(restored.Workspace.ValidateExperienceContainers());
    }

    [Fact]
    public void FormatTwelveRejectsTruncatedPayload()
    {
        var workspace = new StoryWorkspace { Name = "Truncated payload" };
        workspace.AddExperienceContainer(new ExperienceContainerRecord { Name = "Nested data" });

        using var output = new MemoryBinaryStream();
        new StoryWorkspaceBinaryDocument(workspace).Pack(output);
        var truncated = output.ToArray()[..^1];

        using var input = new MemoryBinaryStream(truncated);
        Assert.Throws<EndOfStreamException>(() => new StoryWorkspaceBinaryDocument().Unpack(input));
    }
}
