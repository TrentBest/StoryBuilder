using StoryBuilder.Core.Models;
using StoryBuilder.Core.Services;
using Xunit;

namespace StoryBuilder.Core.Tests;

public sealed class VocabularyIndexTests
{
    [Fact]
    public void VocabularyIndexRejectsUndefinedCategoriesAndCanonStatuses()
    {
        var index = new VocabularyIndex();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            index.AddSynonym("starship", "vessel", (VocabularyCategory)999));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            index.Record("starship", (VocabularyCategory)999, Guid.NewGuid(), "Ship", "Name"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            index.Record("starship", VocabularyCategory.Noun, Guid.NewGuid(), "Ship", "Name",
                status: (CanonStatus)999));
        Assert.Empty(index.Occurrences);

        var occurrence = index.Record("starship", VocabularyCategory.Noun,
            Guid.NewGuid(), "Ship", "Name", status: CanonStatus.Accepted);
        Assert.Equal(CanonStatus.Accepted, occurrence.Status);
    }

    [Fact]
    public void VocabularyIndexRejectsUndefinedCategoryDuringConceptImport()
    {
        var index = new VocabularyIndex();
        var concepts = new[]
        {
            new VocabularyConcept
            {
                CanonicalTerm = "starship",
                Category = (VocabularyCategory)999,
                Synonyms = ["vessel"]
            }
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => index.ImportConcepts(concepts));
        Assert.Empty(index.ExportConcepts());
    }

    [Fact]
    public void VocabularyIndexValidatesCompleteConceptImportBeforeMutatingIndex()
    {
        var index = new VocabularyIndex();
        index.AddSynonym("starship", "vessel", VocabularyCategory.Noun);
        index.Record("vessel", VocabularyCategory.Noun, Guid.NewGuid(), "Ship", "Name");

        var concepts = new[]
        {
            new VocabularyConcept
            {
                CanonicalTerm = "craft",
                Category = VocabularyCategory.Noun,
                Synonyms = ["vehicle"]
            },
            new VocabularyConcept
            {
                CanonicalTerm = "invalid",
                Category = VocabularyCategory.Noun,
                Synonyms = [" "]
            }
        };

        Assert.Throws<ArgumentException>(() => index.ImportConcepts(concepts));

        var exported = Assert.Single(index.ExportConcepts());
        Assert.Equal("starship", exported.CanonicalTerm);
        Assert.Equal(["vessel"], exported.Synonyms);
        var occurrence = Assert.Single(index.Occurrences);
        Assert.Equal("starship", occurrence.CanonicalTerm);
    }
}
