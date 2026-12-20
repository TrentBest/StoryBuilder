using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class ExperienceContainerGraphTests
{
    [Fact]
    public void NestedExperiencesValidateWithoutConfusingContainmentWithPlaces()
    {
        var root = new ExperienceContainerRecord { Name = "Workshop", Sequence = 1 };
        var child = new ExperienceContainerRecord { Name = "StoryBuilder", ParentExperienceId = root.Id, Sequence = 1 };
        var grandchild = new ExperienceContainerRecord { Name = "Archive of Becoming", ParentExperienceId = child.Id, Sequence = 1 };
        var issues = ExperienceContainerGraphValidator.Validate([root, child, grandchild]);
        Assert.Empty(issues);
    }

    [Fact]
    public void ParentMustExistAndCannotBeSelf()
    {
        var id = Guid.NewGuid();
        var missingParent = new ExperienceContainerRecord { ParentExperienceId = Guid.NewGuid() };
        var selfParent = new ExperienceContainerRecord { Id = id, ParentExperienceId = id };
        var issues = ExperienceContainerGraphValidator.Validate([missingParent, selfParent]);
        Assert.Contains(issues, issue => issue.ExperienceId == missingParent.Id && issue.Relationship == "parent");
        Assert.Contains(issues, issue => issue.ExperienceId == id && issue.Relationship == "parent");
    }

    [Fact]
    public void MultiNodeParentCycleIsRejected()
    {
        var firstId = Guid.NewGuid();
        var secondId = Guid.NewGuid();
        var first = new ExperienceContainerRecord { Id = firstId, ParentExperienceId = secondId };
        var second = new ExperienceContainerRecord { Id = secondId, ParentExperienceId = firstId };
        Assert.Contains(ExperienceContainerGraphValidator.Validate([first, second]),
            issue => issue.Relationship == "parent cycle");
    }

    [Fact]
    public void DuplicateIdentityAndInvalidRevisionLineageAreReported()
    {
        var id = Guid.NewGuid();
        var first = new ExperienceContainerRecord { Id = id };
        var duplicate = new ExperienceContainerRecord { Id = id, RevisionNumber = 2 };
        var issues = ExperienceContainerGraphValidator.Validate([first, duplicate]);
        Assert.Contains(issues, issue => issue.Relationship == "identity");
        Assert.Contains(issues, issue => issue.Relationship == "revision lineage");
    }

    [Fact]
    public void TypedReferencesRemainReferencesAndRequireStableMetadata()
    {
        var container = new ExperienceContainerRecord
        {
            ContentReferences =
            [
                new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Scene, TargetId = Guid.NewGuid(), TargetRevisionId = Guid.NewGuid() },
                new ExperienceContentReference { Kind = ExperienceContentReferenceKind.Campaign, TargetId = Guid.NewGuid(), Sequence = 2 }
            ]
        };
        Assert.Empty(ExperienceContainerGraphValidator.Validate([container]));
    }

    [Fact]
    public void DuplicateSiblingOrderAndRevisionIdentityAreRejected()
    {
        var parent = new ExperienceContainerRecord { Name = "Root" };
        var first = new ExperienceContainerRecord { ParentExperienceId = parent.Id, Sequence = 1 };
        var second = new ExperienceContainerRecord
        {
            ParentExperienceId = parent.Id,
            Sequence = 1,
            RevisionId = first.RevisionId
        };

        var issues = ExperienceContainerGraphValidator.Validate([parent, first, second]);

        Assert.Contains(issues, issue => issue.ExperienceId == first.Id && issue.Relationship == "sequence");
        Assert.Contains(issues, issue => issue.ExperienceId == second.Id && issue.Relationship == "sequence");
        Assert.Contains(issues, issue => issue.Relationship == "revision identity");
    }
}
