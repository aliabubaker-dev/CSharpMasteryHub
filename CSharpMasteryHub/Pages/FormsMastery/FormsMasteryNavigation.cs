using CSharpMasteryHub.Models;

namespace CSharpMasteryHub.Pages.FormsMastery;

public sealed record FormsMasteryLesson(int Number, string Slug, string Title, string Stage, string Summary, int Minutes)
{
    public string Url => $"/FormsMastery/{Slug}";
}

public static class FormsMasteryNavigation
{
    public static IReadOnlyList<FormsMasteryLesson> Lessons { get; } = new List<FormsMasteryLesson>
    {
        new(1, "01-UnderstandingForms", "How forms work", "Start here", "Understand the form, the visitor's answers, and how the server replies.", 12),
        new(2, "02-FormControls", "Text boxes, buttons, and labels", "Beginner", "Choose the right field and connect each field to a clear label.", 16),
        new(3, "03-GetAndPost", "GET and POST, simply explained", "Beginner", "Choose how a form sends answers and learn what appears in a URL.", 14),
        new(4, "04-RazorPageForms", "Make your first Razor Pages form", "Beginner", "Build a working page with a form, a PageModel, and a submit button.", 18),
        new(5, "05-ModelBindingAndHandlers", "Receive form values in C#", "Beginner", "Use model binding and the right page handler for a submitted form.", 18),
        new(6, "06-InputModelsAndValidation", "Make form rules", "Beginner to intermediate", "Use a small input model and validation attributes to define good answers.", 18),
        new(7, "07-ValidationFeedback", "Show helpful validation messages", "Intermediate", "Check answers on the server and explain exactly what needs fixing.", 16),
        new(8, "08-ListsAndChoices", "Dropdowns, checkboxes, and lists", "Intermediate", "Build choice fields, bind lists, and handle many form rows.", 20),
        new(9, "09-SavingFormData", "Save form answers to a database", "Intermediate", "Connect a valid form to EF Core and save its answer.", 20),
        new(10, "10-UpdateDeleteAndRedirect", "Edit, delete, and confirm saves", "Intermediate", "Handle edits and deletes, then redirect safely after a save.", 18),
        new(11, "11-SecureForms", "Protect forms and user data", "Advanced", "Use server checks, anti-forgery protection, and safe binding.", 20),
        new(12, "12-FileUploadForms", "Build a safe file upload form", "Advanced", "Set limits, allow only needed file types, and store files safely.", 18),
        new(13, "13-MultiStepForms", "Build a multi-step form", "Advanced", "Keep a visitor's progress across steps and validate each part.", 20),
        new(14, "14-AjaxAndProgressiveEnhancement", "Forms with JavaScript", "Advanced", "Add quick updates without breaking the normal form if JavaScript is off.", 18),
        new(15, "15-TestingForms", "Test your forms", "Advanced", "Check good answers, bad answers, save behavior, and access rules.", 20),
        new(16, "16-AccessibleFormsCapstone", "Capstone: a polished request form", "Advanced", "Build, test, secure, and improve a complete form from start to finish.", 26)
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
