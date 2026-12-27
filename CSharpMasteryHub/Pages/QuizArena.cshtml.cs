using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpMasteryHub.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages;

public class QuizArenaModel : PageModel
{
    private readonly QuizService _quizService;

    public QuizArenaModel(QuizService quizService)
    {
        _quizService = quizService;
    }

    public List<ArenaTopic> Topics { get; private set; } = new();
    public string QuestionsJson { get; private set; } = "[]";
    public int QuestionCount { get; private set; }

    public void OnGet()
    {
        var allQuestions = _quizService.GetAllQuestions();
        QuestionCount = allQuestions.Count;
        QuestionsJson = JsonSerializer.Serialize(allQuestions, new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.Default
        });

        // Offer the main topic pools (per-lesson keys stay available through "Mixed Topics").
        Topics = _quizService.GetAllTopics()
            .Where(topic => !topic.Contains('_'))
            .OrderBy(topic => topic)
            .Select(topic => new ArenaTopic(
                topic,
                allQuestions.Count(q => q.Topic == topic),
                FriendlyLabel(topic)))
            .ToList();
    }

    private static string FriendlyLabel(string topic) => topic switch
    {
        "CSharpFundamentals" => "C# Fundamentals",
        "ClassesAndOOP" => "Classes & OOP",
        "DotNetMaui" => ".NET MAUI",
        "RdlcReports" => "RDLC Reports",
        "VsSqlConnection" => "VS & SQL Connection",
        "Seo" => "SEO Guide",
        "SqlServer" => "SQL Server",
        "RazorPages" => "ASP.NET Core / Razor Pages",
        "ConsoleApp" => "Console Applications",
        "WebsiteDevelopment" => "Website Development",
        "ExtraTopics" => "Extra Topics",
        _ => topic.Replace("_", " ")
    };
}

public record ArenaTopic(string Name, int Count, string Label);
