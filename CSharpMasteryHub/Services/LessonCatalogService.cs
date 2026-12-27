using System.Net;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CSharpMasteryHub.Services;

/// <summary>
/// Provides the list of topics and lessons for client-side progress tracking.
/// Uses the shipped wwwroot/data/lesson-catalog.json in published apps and
/// refreshes automatically from Pages/*.cshtml when source files are present.
/// </summary>
public class LessonCatalogService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.Default,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly Regex H1Regex = new(@"<h1[^>]*>(.*?)</h1>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
    private static readonly Regex TitleRegex = new(@"ViewData\[""Title""\]\s*=\s*""([^""]+)""", RegexOptions.IgnoreCase);
    private static readonly Regex TagRegex = new(@"<[^>]+>");

    private readonly string _json;

    public LessonCatalogService(IWebHostEnvironment environment)
    {
        var pagesDir = Path.Combine(environment.ContentRootPath, "Pages");
        var catalogFile = Path.Combine(environment.WebRootPath, "data", "lesson-catalog.json");

        List<CatalogTopic>? topics = null;

        if (Directory.Exists(pagesDir))
        {
            var latestLesson = Directory.GetFiles(pagesDir, "*.cshtml", SearchOption.AllDirectories)
                .Select(File.GetLastWriteTimeUtc)
                .DefaultIfEmpty(DateTime.MinValue)
                .Max();

            var catalogStamp = File.Exists(catalogFile)
                ? File.GetLastWriteTimeUtc(catalogFile)
                : DateTime.MinValue;

            if (latestLesson > catalogStamp)
            {
                topics = ScanPages(pagesDir);
            }
        }

        if (topics is null && File.Exists(catalogFile))
        {
            try
            {
                topics = JsonSerializer.Deserialize<List<CatalogTopic>>(
                    File.ReadAllText(catalogFile), JsonOptions);
            }
            catch (JsonException)
            {
                topics = null;
            }
        }

        topics ??= Directory.Exists(pagesDir) ? ScanPages(pagesDir) : new List<CatalogTopic>();
        _json = JsonSerializer.Serialize(topics, JsonOptions);
    }

    public string ToJson() => _json;

    private static List<CatalogTopic> ScanPages(string pagesDir)
    {
        var topics = new List<CatalogTopic>();

        foreach (var dir in Directory.GetDirectories(pagesDir).OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
        {
            var slug = Path.GetFileName(dir);
            if (slug.Equals("Shared", StringComparison.OrdinalIgnoreCase)) continue;

            var indexFile = Path.Combine(dir, "Index.cshtml");
            var topicTitle = Prettify(slug);
            if (File.Exists(indexFile))
            {
                var topicText = File.ReadAllText(indexFile);
                topicTitle = ExtractTitle(topicText) ?? topicTitle;
            }

            var lessons = new List<CatalogLesson>();
            foreach (var file in Directory.GetFiles(dir, "*.cshtml")
                         .Where(f => !Path.GetFileName(f).Equals("Index.cshtml", StringComparison.OrdinalIgnoreCase)
                                     && !Path.GetFileName(f).StartsWith('_'))
                         .OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                var name = Path.GetFileNameWithoutExtension(file);
                var text = File.ReadAllText(file);
                lessons.Add(new CatalogLesson(
                    $"/{slug}/{name}",
                    ExtractTitle(text) ?? Prettify(Regex.Replace(name, @"^\d+[-_]?", ""))));
            }

            if (lessons.Count > 0)
            {
                topics.Add(new CatalogTopic(slug, topicTitle, lessons));
            }
        }

        return topics;
    }

    private static string? ExtractTitle(string content)
    {
        var h1 = H1Regex.Match(content);
        if (h1.Success)
        {
            var clean = WebUtility.HtmlDecode(TagRegex.Replace(h1.Groups[1].Value, "").Trim());
            clean = Regex.Replace(clean, @"\s+", " ").Trim();
            if (clean.Length > 0) return clean;
        }

        var viewData = TitleRegex.Match(content);
        if (viewData.Success)
        {
            return WebUtility.HtmlDecode(viewData.Groups[1].Value).Trim();
        }

        return null;
    }

    private static string Prettify(string value) =>
        Regex.Replace(Regex.Replace(value, @"([a-z])([A-Z])", "$1 $2").Replace('_', ' '), @"\s+", " ").Trim();

    public record CatalogLesson(string Url, string Title);
    public record CatalogTopic(string Slug, string Title, List<CatalogLesson> Lessons);
}
