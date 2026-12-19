using FluentAssertions;
using Marginalia.Domain.Models;
using Marginalia.Infrastructure.Services;

namespace Marginalia.Infrastructure.UnitTests.Services;

[TestClass]
[TestCategory("Unit")]
public sealed class FoundrySuggestionServicePromptTests
{
    [TestMethod]
    public void BuildSystemPromptRequiresFactPreservingRewrites()
    {
        var prompt = FoundrySuggestionService.BuildSystemPrompt();

        prompt.Should().Contain("FACT-PRESERVING CONSTRAINTS");
        prompt.Should().Contain("only facts, relationships, and meaning supported by the source text");
        prompt.Should().Contain("unsupported events, timing, frequency, causes");
        prompt.Should().Contain("author guidance changes style, not facts");
    }

    [TestMethod]
    public void BuildChunkUserPromptKeepsGuidanceInUserContent()
    {
        const string Guidance = "Make the prose more narrative and less academic.";
        var target = CreateParagraph("p1", "The market was the center of conversation and trade.");
        var chunk = new[] { (Paragraph: target, GlobalIndex: 0) };

        var prompt = FoundrySuggestionService.BuildChunkUserPrompt(chunk, [], Guidance);

        prompt.Should().Contain("Author guidance:");
        prompt.Should().Contain(Guidance);
        prompt.Should().Contain("does not add permission to change facts");
    }

    [TestMethod]
    public void BuildParagraphAnalysisUserPromptKeepsGuidanceInUserContent()
    {
        const string Guidance = "Use direct, active prose.";
        var target = CreateParagraph("p1", "Residents described the market as the center of routine.");
        var context = new[] { CreateParagraph("p0", "The methodology used mixed methods.") };

        var prompt = FoundrySuggestionService.BuildParagraphAnalysisUserPrompt(target, context, Guidance);

        prompt.Should().Contain("Author guidance:");
        prompt.Should().Contain(Guidance);
        prompt.Should().Contain("CONTEXT ONLY");
        prompt.Should().Contain(context[0].Text);
        prompt.Should().Contain("does not add permission to change facts");
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void BuildParagraphAnalysisUserPromptOmitsAbsentGuidance(string? guidance)
    {
        var target = CreateParagraph("p1", "Original text.");

        var prompt = FoundrySuggestionService.BuildParagraphAnalysisUserPrompt(target, [], guidance);

        prompt.Should().NotContain("Author guidance:");
    }

    private static Paragraph CreateParagraph(string id, string text) =>
        new()
        {
            Id = id,
            Text = text
        };
}
