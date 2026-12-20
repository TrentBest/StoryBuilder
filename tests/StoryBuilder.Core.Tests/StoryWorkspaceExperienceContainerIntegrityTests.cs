using Xunit;
using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;

namespace StoryBuilder.Core.Tests;

public sealed class StoryWorkspaceExperienceContainerIntegrityTests
{
    [Fact]
    public void WholeWorkspaceValidatorIncludesExperienceGraphAndTypedTargetIssues()
    {
        var workspace = new StoryWorkspace();
        var missingParentId = Guid.NewGuid();
        var missingStoryId = Guid.NewGuid();
        var experience = new ExperienceContainerRecord
        {
            Name = "Archive of Becoming",
            ParentExperienceId = missingParentId,
            ContentReferences =
            [
                new ExperienceContentReference
                {
                    Kind = ExperienceContentReferenceKind.Story,
                    TargetId = missingStoryId,
                    Attribution = "StoryBuilder proposal"
                }
            ]
        };
        workspace.AddExperienceContainer(experience);

        var issues = StoryWorkspaceValidator.Validate(workspace);

        Assert.Contains(issues, issue =>
            issue.OwnerType == nameof(ExperienceContainerRecord) &&
            issue.OwnerId == experience.Id &&
            issue.Relationship == "parent" &&
            issue.Message.Contains(missingParentId.ToString(), StringComparison.Ordinal));
        Assert.Contains(issues, issue =>
            issue.OwnerType == nameof(ExperienceContainerRecord) &&
            issue.OwnerId == experience.Id &&
            issue.Relationship == "content target" &&
            issue.Message.Contains(missingStoryId.ToString(), StringComparison.Ordinal));
    }

    [Fact]
    public void WholeWorkspaceValidatorAcceptsValidExperienceComposition()
    {
        var workspace = new StoryWorkspace();
        var premise = new StoryPremise { Title = "The archive remembers" };
        workspace.AddPremise(premise);
        workspace.AddExperienceContainer(new ExperienceContainerRecord
        {
            Name = "Archive of Becoming",
            Attribution = "StoryBuilder",
            ContentReferences =
            [
                new ExperienceContentReference
                {
                    Kind = ExperienceContentReferenceKind.Story,
                    TargetId = premise.Id,
                    Attribution = "StoryBuilder"
                }
            ]
        });

        Assert.Empty(StoryWorkspaceValidator.Validate(workspace));
    }
}
