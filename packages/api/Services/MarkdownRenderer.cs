using Markdig;

namespace NetNotes.Api.Services;

public static class MarkdownRenderer
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .Build();

    public static string ToHtml(string? markdown)
    {
        var content = markdown ?? string.Empty;
        return Markdown.ToHtml(content, Pipeline);
    }
}
