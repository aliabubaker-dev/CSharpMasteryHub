using CSharpMasteryHub.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages.RazorPages;

public class RazorPagesIndexModel : PageModel
{
    public IReadOnlyList<RazorCourseLesson> Lessons => RazorPagesCourseNavigation.Lessons;
    public List<LessonNavItem> SidebarNav { get; private set; } = new();

    public void OnGet()
    {
        SidebarNav = RazorPagesCourseNavigation.BuildSidebar();
    }
}
