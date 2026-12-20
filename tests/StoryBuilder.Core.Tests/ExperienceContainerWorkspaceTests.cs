using StoryBuilder.Core.Models;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class ExperienceContainerWorkspaceTests
{
    [Fact]
    public void WorkspaceOwnsExperienceContainersAndResolvesTypedContentReferences()
    {
        var workspace = new StoryWorkspace();
        var premise = new StoryPremise { Title = "The Archive" };
        var scene = new SceneRecord { Title = "Opening" };
        var campaign = new CampaignRecord { Name = "The First Journey" };
        workspace.AddPremise(premise);
        workspace.AddScene(scene);
        workspace.AddCampaign(campaign);

        var experience = new ExperienceContainerRecord
        {
            Name = "Archive of Becoming",
            ContentReferences =
            [
                new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Story, TargetId = premise.Id },
                new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Scene, TargetId = scene.Id, TargetRevisionId = scene.RevisionId, Sequence = 2 },
                new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Campaign, TargetId = campaign.Id, Sequence = 3 }
            ]
        };

        workspace.AddExperienceContainer(experience);

        Assert.Single(workspace.ExperienceContainers);
        Assert.Empty(workspace.ValidateExperienceContainers());
    }

    [Fact]
    public void WorkspaceReportsDanglingTypedReferencesWithoutRemovingThem()
    {
        var workspace = new StoryWorkspace();
        var targetId = Guid.NewGuid();
        var experience = new ExperienceContainerRecord
        {
            ContentReferences =
            [
                new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Scene, TargetId = targetId }
            ]
        };

        workspace.AddExperienceContainer(experience);

        var issues = workspace.ValidateExperienceContainers();

        Assert.Contains(issues, issue => issue.ExperienceId == experience.Id && issue.Relationship == "content target");
        Assert.Equal(targetId, Assert.Single(workspace.ExperienceContainers).ContentReferences[0].TargetId);
    }

    [Fact]
    public void WorkspaceRejectsDuplicateContainerIdentityAndSupportsReplacement()
    {
        var workspace = new StoryWorkspace();
        var experience = new ExperienceContainerRecord { Name = "Original" };
        workspace.AddExperienceContainer(experience);

        Assert.Throws<InvalidOperationException>(() => workspace.AddExperienceContainer(experience));

        var replacement = experience with { Name = "Revised" };
        workspace.ReplaceExperienceContainer(replacement);

        Assert.Equal("Revised", Assert.Single(workspace.ExperienceContainers).Name);
        Assert.Throws<KeyNotFoundException>(() =>
            workspace.ReplaceExperienceContainer(new ExperienceContainerRecord()));
    }

    [Fact]
    public void WorkspaceValidationResultsHaveDeterministicOrdering()
    {
        var workspace = new StoryWorkspace();
        var second = new ExperienceContainerRecord
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            ContentReferences = [new ExperienceContentReference { TargetId = Guid.NewGuid(), Kind = ExperienceContentReferenceKind.Scene }]
        };
        var first = new ExperienceContainerRecord
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            ContentReferences = [new ExperienceContentReference { TargetId = Guid.NewGuid(), Kind = ExperienceContentReferenceKind.Campaign }]
        };
        workspace.AddExperienceContainer(second);
        workspace.AddExperienceContainer(first);

        var issues = workspace.ValidateExperienceContainers();

        Assert.Equal(issues.OrderBy(issue => issue.ExperienceId)
            .ThenBy(issue => issue.Relationship, StringComparer.Ordinal)
            .ThenBy(issue => issue.Message, StringComparer.Ordinal), issues);
    }

    [Fact]
    public void WorkspaceRejectsSceneReferencePinnedToUnknownRevision()
    {
        var workspace = new StoryWorkspace();
        var scene = new SceneRecord { Title = "Opening" };
        workspace.AddScene(scene);
        var experience = new ExperienceContainerRecord
        {
            ContentReferences =
            [
                new ExperienceContentReference
                {
                    Kind = ExperienceContentReferenceKind.Scene,
                    TargetId = scene.Id,
                    TargetRevisionId = Guid.NewGuid()
                }
            ]
        };
        workspace.AddExperienceContainer(experience);

        Assert.Contains(workspace.ValidateExperienceContainers(),
            issue => issue.ExperienceId == experience.Id && issue.Relationship == "content revision");
    }
}
