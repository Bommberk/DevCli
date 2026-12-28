namespace DevCli.Service;

using Markdig;
using Ganss.Xss;

public class WebsiteService
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .Build();

    public string ConvertMarkdownToHtml(string markdownFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(markdownFilePath);

        string sourcePath = Path.GetFullPath(markdownFilePath);
        string outputPath = Path.Combine(Path.GetDirectoryName(sourcePath)!, "changelog.html");
        if (string.Equals(sourcePath, outputPath, OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
        {
            throw new ArgumentException("The Markdown source must not be changelog.html.", nameof(markdownFilePath));
        }

        string markdown = File.ReadAllText(sourcePath);
        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedAttributes.Add("class");
        string html = sanitizer.Sanitize(Markdown.ToHtml(markdown, Pipeline));

        string temporaryPath = Path.Combine(Path.GetDirectoryName(outputPath)!, $".{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporaryPath, html);
            File.Move(temporaryPath, outputPath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }

        return outputPath;
    }
}