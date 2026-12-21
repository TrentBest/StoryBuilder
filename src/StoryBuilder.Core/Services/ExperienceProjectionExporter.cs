using System.Text.Json;
using System.Text.Json.Serialization;
using StoryBuilder.Core.Models;

namespace StoryBuilder.Core.Services;

/// <summary>
/// Exports an Experience as a medium/host declaration without copying canon or activating a
/// runtime. Hosts remain responsible for lifecycle, authorization, input, and presentation.
/// </summary>
public static class ExperienceProjectionExporter
{
    private static readonly JsonSerializerOptions ArtifactJsonOptions = CreateArtifactJsonOptions();

    public static ExperienceProjection Export(
        StoryWorkspace workspace,
        Guid experienceId,
        string medium,
        string host,
        string outputProfile)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        if (string.IsNullOrWhiteSpace(medium))
            throw new ArgumentException("A projection medium is required.", nameof(medium));
        if (string.IsNullOrWhiteSpace(host))
            throw new ArgumentException("A projection host is required.", nameof(host));
        if (string.IsNullOrWhiteSpace(outputProfile))
            throw new ArgumentException("An output profile is required.", nameof(outputProfile));

        var issues = workspace.ValidateExperienceContainers();
        if (issues.Count != 0)
            throw new InvalidOperationException(
                "Cannot project an invalid Experience workspace: " +
                string.Join(" ", issues.Select(issue => issue.Message)));

        var experience = workspace.ExperienceContainers.SingleOrDefault(item => item.Id == experienceId)
            ?? throw new KeyNotFoundException($"Experience '{experienceId}' does not exist.");

        var children = workspace.ExperienceContainers
            .Where(item => item.ParentExperienceId == experience.Id)
            .OrderBy(item => item.Sequence)
            .ThenBy(item => item.Id)
            .Select(item => new ExperienceProjectionChildReference
            {
                ExperienceId = item.Id,
                RevisionId = item.RevisionId,
                Sequence = item.Sequence,
                Attribution = item.Attribution
            })
            .ToList();

        return new ExperienceProjection
        {
            WorkspaceId = workspace.Id,
            ExperienceId = experience.Id,
            ExperienceRevisionId = experience.RevisionId,
            Medium = medium.Trim(),
            Host = host.Trim(),
            OutputProfile = outputProfile.Trim(),
            Content = experience.ContentReferences
                .OrderBy(reference => reference.Sequence)
                .ThenBy(reference => reference.Id)
                .Select(reference => new ExperienceProjectionContentReference
                {
                    ReferenceId = reference.Id,
                    Kind = reference.Kind,
                    TargetId = reference.TargetId,
                    TargetRevisionId = reference.TargetRevisionId,
                    Sequence = reference.Sequence,
                    Attribution = reference.Attribution
                })
                .ToList(),
            Children = children
        };
    }

    /// <summary>Wraps a validated projection in the stable v1 transport envelope.</summary>
    public static ExperienceProjectionArtifact ExportArtifact(
        StoryWorkspace workspace,
        Guid experienceId,
        string medium,
        string host,
        string outputProfile) =>
        new()
        {
            Schema = ExperienceProjectionArtifact.CurrentSchema,
            Projection = Export(workspace, experienceId, medium, host, outputProfile)
        };

    /// <summary>Serializes a v1 artifact using camel-case JSON and string-valued reference kinds.</summary>
    public static string SerializeArtifact(ExperienceProjectionArtifact artifact)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        if (!string.Equals(artifact.Schema, ExperienceProjectionArtifact.CurrentSchema, StringComparison.Ordinal))
            throw new ArgumentException("The Experience projection artifact schema is not supported.", nameof(artifact));
        ArgumentNullException.ThrowIfNull(artifact.Projection);
        return JsonSerializer.Serialize(artifact, ArtifactJsonOptions);
    }

    private static JsonSerializerOptions CreateArtifactJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        return options;
    }
}
