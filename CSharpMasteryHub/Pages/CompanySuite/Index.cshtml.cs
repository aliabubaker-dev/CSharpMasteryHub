using CSharpMasteryHub.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages.CompanySuite;

public class CompanySuiteIndexModel : PageModel
{
    public IReadOnlyList<CompanySuiteModule> Modules => CompanySuiteNavigation.Modules;
    public List<LessonNavItem> SidebarNav { get; private set; } = new();

    public void OnGet()
    {
        SidebarNav = CompanySuiteNavigation.BuildSidebar();
    }
}
