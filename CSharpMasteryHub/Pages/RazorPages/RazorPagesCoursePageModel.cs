using CSharpMasteryHub.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages.RazorPages;

public class RazorPagesCoursePageModel : PageModel
{
    public List<LessonNavItem> SidebarNav { get; private set; } = new();

    public void OnGet()
    {
        SidebarNav = RazorPagesCourseNavigation.BuildSidebar(HttpContext.Request.Path.Value);
    }
}
