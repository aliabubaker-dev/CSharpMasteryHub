using CSharpMasteryHub.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages.FormsMastery;

public class FormsMasteryIndexModel : PageModel
{
    public IReadOnlyList<FormsMasteryLesson> Lessons => FormsMasteryNavigation.Lessons;
    public List<LessonNavItem> SidebarNav { get; private set; } = new();

    public void OnGet()
    {
        SidebarNav = FormsMasteryNavigation.BuildSidebar();
    }
}
