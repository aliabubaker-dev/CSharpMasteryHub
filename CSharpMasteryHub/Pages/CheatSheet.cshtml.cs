using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages;

public class CheatSheetModel : PageModel
{
    public List<CheatSheetCategory> Categories { get; private set; } = new();
    public List<CheatSheetSnippet> Snippets { get; private set; } = new();

    public void OnGet()
    {
        Categories = new List<CheatSheetCategory>
        {
            new("Fundamentals", "fa-code", "Language essentials"),
            new("Collections & LINQ", "fa-filter", "Query and shape data"),
            new("Modern C#", "fa-bolt", "C# 9–12 features"),
            new("OOP & Patterns", "fa-cubes", "Design and structure"),
            new("ASP.NET Core", "fa-globe", "Web apps and APIs"),
            new("SQL & EF Core", "fa-database", "Data access")
        };

        Snippets = new List<CheatSheetSnippet>
        {
            // ===== FUNDAMENTALS =====
            new("Fundamentals", "Interpolated Strings & Verbatim Text", "Beginner",
                "Combine readable formatting with raw multi-line text.",
                "string name = \"C# Mastery Hub\";\nstring greeting = $\"Welcome to {name}!\";\nstring path = @\"C:\\Projects\\Hero\\App.cs\";\nConsole.WriteLine($\"{greeting} ({DateTime.Now:yyyy-MM-dd})\");"),

            new("Fundamentals", "Null-Coalescing & Null-Conditional", "Beginner",
                "Avoid NullReferenceException with ?. and ?? / ??=.",
                "string? nickname = user?.Profile?.Nickname;\nstring displayName = nickname ?? \"Guest\";\n\n// Assign only if currently null\ndisplayName ??= \"Anonymous\";\nint length = user?.Name?.Length ?? 0;"),

            new("Fundamentals", "Switch Expressions", "Beginner",
                "Turn multi-branch decisions into a single concise expression.",
                "string Level(int score) => score switch\n{\n    >= 90 => \"Master\",\n    >= 70 => \"Advanced\",\n    >= 50 => \"Intermediate\",\n    _ => \"Beginner\"\n};\n\nConsole.WriteLine(Level(84)); // Advanced"),

            new("Fundamentals", "Records & Init-Only Properties", "Intermediate",
                "Immutable value-like models with built-in equality and with-expressions.",
                "public record Person(string Name, int Age);\n\nvar ada = new Person(\"Ada\", 36);\nvar older = ada with { Age = 37 };\n\nConsole.WriteLine(ada == new Person(\"Ada\", 36)); // True"),

            // ===== COLLECTIONS & LINQ =====
            new("Collections & LINQ", "Filter, Project & Sort with LINQ", "Beginner",
                "The classic Where → OrderBy → Select pipeline.",
                "var topStudents = students\n    .Where(s => s.Score >= 80)\n    .OrderByDescending(s => s.Score)\n    .Select(s => new { s.Name, s.Score })\n    .Take(5)\n    .ToList();"),

            new("Collections & LINQ", "GroupBy & Aggregation", "Intermediate",
                "Group rows and compute summary values per group.",
                "var byTopic = quizzes\n    .GroupBy(q => q.Topic)\n    .Select(g => new\n    {\n        Topic = g.Key,\n        Count = g.Count(),\n        Average = g.Average(q => q.Score)\n    })\n    .OrderByDescending(x => x.Average);"),

            new("Collections & LINQ", "Safe Dictionary Lookup", "Beginner",
                "Use TryGetValue or GetValueOrDefault instead of throwing KeyNotFoundException.",
                "var scores = new Dictionary<string, int>\n{\n    [\"Alice\"] = 95,\n    [\"Bob\"] = 78\n};\n\nif (scores.TryGetValue(\"Alice\", out int alice))\n    Console.WriteLine(alice);\n\nint bob = scores.GetValueOrDefault(\"Bob\", 0);"),

            new("Collections & LINQ", "Any, All & FirstOrDefault", "Beginner",
                "Fast existence checks without enumerating the whole collection.",
                "bool hasBeginner = lessons.Any(l => l.Level == \"Beginner\");\nbool allPublished = lessons.All(l => l.IsPublished);\nvar first = lessons.FirstOrDefault(l => l.Topic == \"OOP\");\nif (first is not null) Console.WriteLine(first.Title);"),

            new("Collections & LINQ", "Deferred Execution vs ToList", "Intermediate",
                "Know when a LINQ query actually runs.",
                "IEnumerable<int> query = numbers.Where(n => n % 2 == 0);\n// Not executed yet\n\nnumbers.Add(4);\nvar snapshot = query.ToList(); // Runs now, includes 4\nvar count = query.Count();     // Runs again"),

            // ===== MODERN C# =====
            new("Modern C#", "async / await with Cancellation", "Intermediate",
                "Non-blocking I/O with cooperative cancellation and ConfigureAwait.",
                "public async Task<string> LoadAsync(string url, CancellationToken ct)\n{\n    using var client = new HttpClient();\n    using var response = await client\n        .GetAsync(url, ct)\n        .ConfigureAwait(false);\n    response.EnsureSuccessStatusCode();\n    return await response.Content.ReadAsStringAsync(ct);\n}"),

            new("Modern C#", "using Declarations", "Beginner",
                "Drop braces while keeping deterministic disposal.",
                "using var stream = File.OpenRead(\"data.txt\");\nusing var reader = new StreamReader(stream);\nvar content = await reader.ReadToEndAsync();\n// Both disposed automatically at end of scope"),

            new("Modern C#", "Pattern Matching with is and and/or", "Intermediate",
                "Combine type checks, relational patterns, and logical operators.",
                "string Describe(object value) => value switch\n{\n    int n when n is >= 1 and <= 10 => $\"Small: {n}\",\n    string { Length: > 0 } s        => $\"Text: {s}\",\n    null                            => \"Nothing\",\n    _                               => \"Something else\"\n};"),

            new("Modern C#", "Target-Typed new & Collection Expressions", "Modern",
                "Let the target type do the talking (C# 9 / C# 12).",
                "List<string> topics = [\"OOP\", \"LINQ\", \"ASP.NET\"];\nint[] numbers = [1, 2, 3, 4, 5];\n\nDictionary<string, List<int>> lookup = new()\n{\n    [\"even\"] = [2, 4, 6],\n    [\"odd\"]  = [1, 3, 5]\n};"),

            // ===== OOP & PATTERNS =====
            new("OOP & Patterns", "Interface + Dependency Injection", "Intermediate",
                "Depend on abstractions so implementations stay swappable.",
                "public interface IEmailSender\n{\n    Task SendAsync(string to, string subject);\n}\n\n// In Program.cs\nbuilder.Services.AddScoped<IEmailSender, SmtpEmailSender>();\n\n// In a Razor Page model\npublic NewsletterModel(IEmailSender email) => _email = email;"),

            new("OOP & Patterns", "Extension Methods", "Beginner",
                "Add behavior to existing types without inheritance.",
                "public static class StringExtensions\n{\n    public static string ToSlug(this string text) =>\n        text.Trim().ToLowerInvariant().Replace(' ', '-');\n}\n\n// Usage\nvar slug = \"C# Mastery Hub\".ToSlug(); // \"c#-mastery-hub\""),

            new("OOP & Patterns", "Generic Constraints", "Advanced",
                "Require capabilities on a generic type parameter.",
                "public static T MaxBy<T, TKey>(\n    this IEnumerable<T> items, Func<T, TKey> selector)\n    where T : notnull\n    where TKey : IComparable<TKey>\n{\n    return items.MaxBy(selector)!;\n}"),

            new("OOP & Patterns", "sealed record + Static Factory", "Advanced",
                "Protect invariants by controlling how objects are created.",
                "public sealed record Money(decimal Amount, string Currency)\n{\n    public static Money Usd(decimal amount) => new(amount, \"USD\");\n\n    public Money Add(Money other) =>\n        Currency == other.Currency\n            ? new Money(Amount + other.Amount, Currency)\n            : throw new InvalidOperationException(\"Currency mismatch\");\n}"),

            // ===== ASP.NET CORE =====
            new("ASP.NET Core", "Minimal API Endpoint", "Beginner",
                "A complete HTTP endpoint in just a few lines.",
                "app.MapPost(\"/api/quiz/answer\", async (\n    AnswerRequest request, QuizService quiz) =>\n{\n    if (string.IsNullOrWhiteSpace(request.Topic))\n        return Results.BadRequest(new { error = \"Topic required\" });\n\n    var questions = quiz.GetQuizQuestions(request.Topic);\n    return Results.Ok(new { count = questions.Count });\n});"),

            new("ASP.NET Core", "Razor Page Handler + Antiforgery", "Intermediate",
                "GET/POST handlers on a PageModel with bound form data.",
                "public class ContactModel : PageModel\n{\n    [BindProperty] public string Email { get; set; } = \"\";\n    public string? Message { get; private set; }\n\n    public void OnGet() { }\n\n    public IActionResult OnPost()\n    {\n        if (!ModelState.IsValid) return Page();\n        Message = $\"Thanks, {Email}!\";\n        return RedirectToPage();\n    }\n}"),

            new("ASP.NET Core", "Register & Resolve Services", "Beginner",
                "Scoped services are created once per HTTP request.",
                "// Program.cs\nbuilder.Services.AddScoped<QuizService>();\nbuilder.Services.AddSingleton<SeoService>();\n\n// Constructor injection\npublic class QuizArenaModel(QuizService quiz)\n{\n    private readonly QuizService _quiz = quiz;\n}"),

            new("ASP.NET Core", "Custom Middleware", "Advanced",
                "Add headers or short-circuit requests in the pipeline.",
                "app.Use(async (context, next) =>\n{\n    context.Response.Headers[\"X-Content-Type-Options\"] = \"nosniff\";\n    context.Response.Headers[\"X-Frame-Options\"] = \"DENY\";\n    await next();\n});"),

            // ===== SQL & EF CORE =====
            new("SQL & EF Core", "Parameterized ADO.NET Query", "Intermediate",
                "Always bind user input as a parameter — never concatenate SQL.",
                "await using var conn = new SqlConnection(connectionString);\nawait conn.OpenAsync();\nawait using var cmd = new SqlCommand(\n    \"SELECT Name FROM Students WHERE Age > @MinAge\", conn);\ncmd.Parameters.AddWithValue(\"@MinAge\", 18);\nawait using var reader = await cmd.ExecuteReaderAsync();\nwhile (await reader.ReadAsync())\n    Console.WriteLine(reader[\"Name\"]);"),

            new("SQL & EF Core", "EF Core Query + Save Changes", "Intermediate",
                "Translate LINQ to SQL and persist changes asynchronously.",
                "var active = await db.Students\n    .Where(s => s.IsActive && s.Score >= 70)\n    .OrderByDescending(s => s.Score)\n    .Take(10)\n    .ToListAsync(ct);\n\nactive[0].Score += 5;\nawait db.SaveChangesAsync(ct);"),

            new("SQL & EF Core", "Explicit Transaction", "Advanced",
                "Keep multiple writes atomic when they must succeed together.",
                "await using var tx = await db.Database.BeginTransactionAsync();\ntry\n{\n    db.Orders.Add(order);\n    db.Stock.Remove(stock);\n    await db.SaveChangesAsync();\n    await tx.CommitAsync();\n}\ncatch\n{\n    await tx.RollbackAsync();\n    throw;\n}")
        };
    }
}

public record CheatSheetCategory(string Name, string Icon, string Description);

public record CheatSheetSnippet(
    string Category,
    string Title,
    string Level,
    string Summary,
    string Code);
