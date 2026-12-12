using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using StoryBuilder.Persistence;
using TheSingularityWorkshop.FSM_Serialization;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class OrganizationGraphTests
{
    [Fact]
    public void OrganizationMetadataAndAttributedRelationshipsRoundTripInFormatEight()
    {
        var session = new StoryBuilderSession("Organization graph");
        var source = new SourceRecord { Title = "Imperial archive", SourceType = "Archive" };
        session.Workspace.AddSource(source);
        var empire = session.CreateOrganization("The Empire", "Government");
        var house = session.CreateOrganization("House Veyr", "House");
        empire = session.UpdateOrganization(empire with
        {
            FoundingPeriod = "Early consolidation",
            ActivePeriod = "Imperial era",
            SourceIds = [source.Id]
        });
        var parentage = session.CreateOrganizationRelationship(
            empire.Id, house.Id, OrganizationRelationshipKind.ParentOf,
            "Imperial archive", "Veyr is represented as a constituent House.", [source.Id]);
        var alliance = session.CreateOrganizationRelationship(
            house.Id, empire.Id, OrganizationRelationshipKind.AlliedWith,
            "Author", "An attributed relationship may have a different direction and status.");
        session.UpdateOrganizationRelationship(alliance with { Status = CanonStatus.Accepted });
        var succession = session.CreateOrganizationRelationship(
            house.Id, empire.Id, OrganizationRelationshipKind.SuccessorOf,
            "Imperial archive", "A successor edge is stored in its authored direction.", [source.Id]);
        var claim = session.AddHistoricalClaim(new HistoricalClaim
        {
            Statement = "House Veyr signed the compact.",
            SourceIds = [source.Id],
            RelatedEntityIds = [house.Id],
            Status = CanonStatus.Proposed
        });

        using var output = new MemoryBinaryStream();
        StoryWorkspaceBinaryDocument.FromSession(session).Pack(output);
        var bytes = output.ToArray();
        Assert.Equal(8, BitConverter.ToInt32(bytes, 4));

        using var input = new MemoryBinaryStream(bytes);
        var restored = new StoryWorkspaceBinaryDocument();
        restored.Unpack(input);

        var restoredEmpire = Assert.Single(restored.Workspace.Organizations.Where(item => item.Id == empire.Id));
        Assert.Equal("Early consolidation", restoredEmpire.FoundingPeriod);
        Assert.Equal("Imperial era", restoredEmpire.ActivePeriod);
        Assert.Equal(source.Id, Assert.Single(restoredEmpire.SourceIds));
        var restoredParentage = Assert.Single(restored.Workspace.OrganizationRelationships.Where(item => item.Id == parentage.Id));
        Assert.Equal(OrganizationRelationshipKind.ParentOf, restoredParentage.Kind);
        Assert.Equal(empire.Id, restoredParentage.SourceOrganizationId);
        Assert.Equal(house.Id, restoredParentage.TargetOrganizationId);
        Assert.Equal("Imperial archive", restoredParentage.Attribution);
        Assert.Equal(source.Id, Assert.Single(restoredParentage.SourceIds));
        var restoredAlliance = Assert.Single(restored.Workspace.OrganizationRelationships.Where(item => item.Id == alliance.Id));
        Assert.Equal(CanonStatus.Accepted, restoredAlliance.Status);
        var restoredSuccession = Assert.Single(restored.Workspace.OrganizationRelationships.Where(item => item.Id == succession.Id));
        Assert.Equal(OrganizationRelationshipKind.SuccessorOf, restoredSuccession.Kind);
        Assert.Equal(source.Id, Assert.Single(restoredSuccession.SourceIds));
        var restoredClaim = Assert.Single(restored.Workspace.HistoricalClaims);
        Assert.Equal(claim.Id, restoredClaim.Id);
        Assert.Equal(CanonStatus.Proposed, restoredClaim.Status);
        Assert.Equal(source.Id, Assert.Single(restoredClaim.SourceIds));
        Assert.Equal(house.Id, Assert.Single(restoredClaim.RelatedEntityIds));
        Assert.Empty(StoryWorkspaceValidator.Validate(restored.Workspace));
    }

    [Fact]
    public void ParentAndPredecessorRelationshipsRejectDirectedCyclesDuringValidation()
    {
        var workspace = new StoryWorkspace();
        var first = new OrganizationRecord { Name = "First" };
        var second = new OrganizationRecord { Name = "Second" };
        workspace.AddOrganization(first);
        workspace.AddOrganization(second);
        workspace.AddOrganizationRelationship(new OrganizationRelationshipRecord
        {
            SourceOrganizationId = first.Id,
            TargetOrganizationId = second.Id,
            Kind = OrganizationRelationshipKind.ParentOf
        });
        workspace.AddOrganizationRelationship(new OrganizationRelationshipRecord
        {
            SourceOrganizationId = second.Id,
            TargetOrganizationId = first.Id,
            Kind = OrganizationRelationshipKind.ParentOf
        });
        workspace.AddOrganizationRelationship(new OrganizationRelationshipRecord
        {
            SourceOrganizationId = first.Id,
            TargetOrganizationId = second.Id,
            Kind = OrganizationRelationshipKind.PredecessorOf
        });
        workspace.AddOrganizationRelationship(new OrganizationRelationshipRecord
        {
            SourceOrganizationId = first.Id,
            TargetOrganizationId = second.Id,
            Kind = OrganizationRelationshipKind.SuccessorOf
        });

        var issues = StoryWorkspaceValidator.Validate(workspace);
        Assert.Contains(issues, issue => issue.Relationship == "ParentOf cycle");
        Assert.Contains(issues, issue => issue.Relationship == "PredecessorOf/SuccessorOf cycle");
    }

    [Fact]
    public void RelationshipValidationPreservesAttributionAndChecksOrganizationAndSourceReferences()
    {
        var workspace = new StoryWorkspace();
        var first = new OrganizationRecord { Name = "First", SourceIds = [Guid.NewGuid()] };
        var second = new OrganizationRecord { Name = "Second" };
        workspace.AddOrganization(first);
        workspace.AddOrganization(second);
        var relationship = new OrganizationRelationshipRecord
        {
            SourceOrganizationId = first.Id,
            TargetOrganizationId = second.Id,
            Attribution = "Unverified chronicle",
            SourceIds = [Guid.NewGuid()]
        };
        workspace.AddOrganizationRelationship(relationship);

        var issues = StoryWorkspaceValidator.Validate(workspace);
        Assert.Contains(issues, issue => issue.OwnerType == nameof(OrganizationRecord) && issue.Relationship == "source");
        Assert.Contains(issues, issue => issue.OwnerType == nameof(OrganizationRelationshipRecord) && issue.Relationship == "source");
        Assert.DoesNotContain(issues, issue => issue.Relationship == "attribution");
    }

    [Fact]
    public void WorkspaceRejectsSelfRelationshipsAndMissingOrganizationEndpoints()
    {
        var workspace = new StoryWorkspace();
        var organization = new OrganizationRecord { Name = "First" };
        workspace.AddOrganization(organization);

        Assert.Throws<InvalidOperationException>(() => workspace.AddOrganizationRelationship(
            new OrganizationRelationshipRecord
            {
                SourceOrganizationId = organization.Id,
                TargetOrganizationId = organization.Id
            }));
        Assert.Throws<KeyNotFoundException>(() => workspace.AddOrganizationRelationship(
            new OrganizationRelationshipRecord
            {
                SourceOrganizationId = organization.Id,
                TargetOrganizationId = Guid.NewGuid()
            }));
    }
}
