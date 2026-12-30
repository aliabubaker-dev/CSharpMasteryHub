using CSharpMasteryHub.Models;

namespace CSharpMasteryHub.Pages.CompanySuite;

public sealed record CompanySuiteModule(int Number, string Slug, string Department, string Title, string Stage, string Summary, int Minutes)
{
    public string Url => $"/CompanySuite/{Slug}";
}

public static class CompanySuiteNavigation
{
    public static IReadOnlyList<CompanySuiteModule> Modules { get; } = new List<CompanySuiteModule>
    {
        new(1, "01-EmployeeDirectory", "Foundation + HR", "Project 1: Employee Directory", "Start small", "Create one shared solution, create the SQL Server database in SSMS, connect it to Razor Pages, and build the employee list and form.", 35),
        new(2, "02-LeaveRequests", "HR", "Project 2: Leave Requests", "Beginner", "Let employees ask for time off and let a manager review the request.", 35),
        new(3, "03-Attendance", "HR", "Project 3: Attendance and Timesheets", "Beginner to intermediate", "Record work days, hours, and corrections with clear date and time rules.", 35),
        new(4, "04-Recruitment", "HR", "Project 4: Recruitment and Onboarding", "Intermediate", "Track job openings and candidates, then connect an accepted candidate to an employee record.", 35),
        new(5, "05-AssetTracking", "Administration", "Project 5: Company Assets", "Intermediate", "Track computers and equipment, assign them to employees, and record returns.", 35),
        new(6, "06-PurchaseApprovals", "Administration", "Project 6: Purchase Requests", "Intermediate", "Submit a purchase request and record who approved or declined it.", 35),
        new(7, "07-PoliciesAndDocuments", "Administration", "Project 7: Policies and Documents", "Intermediate to advanced", "Manage policy versions and store documents with safe file rules.", 35),
        new(8, "08-WorkOrdersAndInventory", "Operations", "Project 8: Work Orders and Inventory", "Advanced", "Track work that must be done and the stock used to finish it.", 40),
        new(9, "09-WorkflowAndAudit", "All departments", "Project 9: Approvals and Audit Trail", "Advanced", "Connect HR, Admin, and Operations tasks with manager roles and a change history.", 40),
        new(10, "10-IntegratedDashboard", "All departments", "Project 10: Company Dashboard", "Advanced / final project", "Bring the departments together with useful reports, tests, and a release checklist.", 40)
    };

    public static List<LessonNavItem> BuildSidebar(string? currentPath = null)
    {
        var path = currentPath?.TrimEnd('/') ?? string.Empty;
        return Modules.Select(module => new LessonNavItem
        {
            Title = module.Title,
            Url = module.Url,
            IsActive = string.Equals(path, module.Url, StringComparison.OrdinalIgnoreCase)
        }).ToList();
    }
}
