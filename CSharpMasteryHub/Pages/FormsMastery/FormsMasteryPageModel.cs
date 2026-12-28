using CSharpMasteryHub.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages.FormsMastery;

public class FormsMasteryPageModel : PageModel
{
    public List<LessonNavItem> SidebarNav { get; private set; } = new();

    public void OnGet()
    {
        SidebarNav = FormsMasteryNavigation.BuildSidebar(HttpContext.Request.Path.Value);
    }
}
