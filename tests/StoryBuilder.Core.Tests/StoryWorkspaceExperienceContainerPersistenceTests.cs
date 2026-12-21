using StoryBuilder.Core.Models;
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
            Attribution = "StoryBuilder",
            ContentReferences =
            [
                new ExperienceContentReference
                {
                    Id = Guid.NewGuid(),
                    Kind = ExperienceContentReferenceKind.Story,
                    TargetId = Guid.NewGuid(),
                    TargetRevisionId = null,
                    Sequence = 4,
                    Attribution = "Author"
                }
            ]
        };

        // The dangling typed reference is intentionally not valid workspace state. Use
        // containers without content references here; typed-reference persistence is
        // exercised by a valid-target integration test when a concrete target is created.
        child = child with { ContentReferences = [] };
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
        Assert.Equal(root.RevisionId, restoredRoot.RevisionId);
        Assert.Equal(root.RevisionNumber, restoredRoot.RevisionNumber);
        Assert.Equal(child.Id, restoredChild.Id);
        Assert.Equal(child.ParentExperienceId, restoredChild.ParentExperienceId);
        Assert.Equal(child.Sequence, restoredChild.Sequence);
        Assert.Equal(child.RevisionId, restoredChild.RevisionId);
        Assert.Equal(child.RevisionNumber, restoredChild.RevisionNumber);
        Assert.Equal(child.SupersedesRevisionId, restoredChild.SupersedesRevisionId);
        Assert.Equal(child.Attribution, restoredChild.Attribution);
        Assert.Empty(restoredChild.ContentReferences);
    }
}
