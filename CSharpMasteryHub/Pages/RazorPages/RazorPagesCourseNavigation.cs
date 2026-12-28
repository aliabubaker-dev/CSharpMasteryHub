using CSharpMasteryHub.Models;

namespace CSharpMasteryHub.Pages.RazorPages;

public sealed record RazorCourseLesson(int Number, string Slug, string Title, string Stage, string Summary, int Minutes)
{
    public string Url => $"/RazorPages/{Slug}";
}

public static class RazorPagesCourseNavigation
{
    public static IReadOnlyList<RazorCourseLesson> Lessons { get; } = new List<RazorCourseLesson>
    {
        new(1, "01-MvcVsRazorPages", "What Razor Pages are", "Start here", "See how a web page works and why Razor Pages are a friendly way to build one.", 12),
        new(2, "02-PageModelAndRouting", "Create your first web app", "Beginner", "Set up Visual Studio, run a Razor Pages app, and learn what the project folders hold.", 18),
        new(3, "03-TagHelpers", "Razor syntax, pages, and URLs", "Beginner", "Connect a page to C# code, show data, and understand the URL in your browser.", 18),
        new(4, "04-FormsAndModelBinding", "Forms and model binding", "Beginner", "Build a form and let ASP.NET Core move what the user typed into C# values.", 18),
        new(5, "05-ValidationDataAnnotations", "Check user input", "Beginner", "Show kind, useful messages when a form is empty or contains the wrong value.", 16),
        new(6, "06-PartialsAndLayouts", "Layouts, shared parts, and styles", "Beginner to intermediate", "Give pages the same header and footer, reuse pieces, and add CSS and JavaScript.", 18),
        new(7, "07-DependencyInjection", "Databases and EF Core", "Intermediate", "Connect a SQL Server database, map it to C# classes, and learn how ASP.NET Core provides a DbContext.", 20),
        new(8, "08-FullCrudProject", "Build a small CRUD app", "Intermediate", "Use EF Core to create, read, update, and delete saved task records.", 24),
        new(9, "09-SearchAndPaging", "Search, sort, and page results", "Intermediate", "Help people find a record without loading every row at once.", 18),
        new(10, "10-TempDataAndState", "TempData, session, and cookies", "Intermediate", "Use short-lived messages, browser cookies, and session values in the right way.", 16),
        new(11, "11-LoginAndAuthorization", "Login and control access", "Advanced", "Add sign-in and make sure only the right people can open protected pages.", 22),
        new(12, "12-WebSecurity", "Keep your web app safer", "Advanced", "Learn practical safety habits for forms, secrets, output, and user data.", 20),
        new(13, "13-FileUploads", "Upload and download files", "Advanced", "Accept useful files carefully and give users a safe way to download them.", 18),
        new(14, "14-ErrorsAndLogging", "Handle errors and keep useful logs", "Advanced", "Show friendly error pages and record details that help you fix problems.", 18),
        new(15, "15-AsyncAndHttp", "Async pages and web requests", "Advanced", "Keep the app responsive while it waits for a database or another website.", 18),
        new(16, "16-TestingRazorPages", "Test your Razor Pages app", "Advanced", "Check page behavior automatically so changes are less likely to break old work.", 20),
        new(17, "17-PublishRazorPages", "Publish your website", "Advanced", "Prepare settings and publish a working app so other people can visit it.", 20),
        new(18, "18-CapstoneAndNextSteps", "Capstone: build a small site", "Advanced", "Put the course together in a finished project and make a plan for what to learn next.", 30)
    };

    public static List<LessonNavItem> BuildSidebar(string? currentPath = null)
    {
        var path = currentPath?.TrimEnd('/') ?? string.Empty;
        return Lessons.Select(lesson => new LessonNavItem
        {
            Title = lesson.Title,
            Url = lesson.Url,
            IsActive = string.Equals(path, lesson.Url, StringComparison.OrdinalIgnoreCase)
        }).ToList();
    }
}
