namespace CSharpMasteryHub.Pages.CompanySuite;

public sealed record CompanySuiteTreeRow(string Label, int Depth, string State);

public static class CompanySuiteTree
{
    private sealed record TrackedFile(string Path, int AddedIn, int[]? EditedIn = null);

    private static readonly TrackedFile[] Files =
    {
        new("CompanySuite.sln", 1),
        new("src/CompanySuite.Web/CompanySuite.Web.csproj", 1),
        new("src/CompanySuite.Web/Program.cs", 1, new[] { 8, 9 }),
        new("src/CompanySuite.Web/appsettings.Development.json", 1),
        new("src/CompanySuite.Web/Pages/Shared/_Layout.cshtml", 1, new[] { 10 }),
        new("src/CompanySuite.Web/Pages/Employees/Index.cshtml", 1),
        new("src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", 1),
        new("src/CompanySuite.Domain/CompanySuite.Domain.csproj", 1),
        new("src/CompanySuite.Domain/Employees/Employee.cs", 1),
        new("src/CompanySuite.Application/CompanySuite.Application.csproj", 1),
        new("src/CompanySuite.Application/Employees/EmployeeInput.cs", 1),
        new("src/CompanySuite.Infrastructure/CompanySuite.Infrastructure.csproj", 1),
        new("src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", 1, new[] { 2, 3, 4, 5, 6, 7, 8, 9 }),
        new("tests/CompanySuite.Tests/CompanySuite.Tests.csproj", 1),

        new("src/CompanySuite.Domain/Leave/LeaveRequest.cs", 2),
        new("src/CompanySuite.Application/Leave/LeaveRequestInput.cs", 2),
        new("src/CompanySuite.Application/Leave/LeaveRequestRules.cs", 2),
        new("src/CompanySuite.Web/Pages/Leave/Index.cshtml", 2),
        new("src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", 2),
        new("tests/CompanySuite.Tests/LeaveRequestRulesTests.cs", 2),

        new("src/CompanySuite.Domain/Attendance/TimeEntry.cs", 3),
        new("src/CompanySuite.Application/Attendance/TimeEntryInput.cs", 3),
        new("src/CompanySuite.Application/Attendance/TimeEntryRules.cs", 3),
        new("src/CompanySuite.Web/Pages/Attendance/Index.cshtml", 3),
        new("src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", 3),
        new("tests/CompanySuite.Tests/TimeEntryRulesTests.cs", 3),

        new("src/CompanySuite.Domain/Recruitment/JobOpening.cs", 4),
        new("src/CompanySuite.Domain/Recruitment/Candidate.cs", 4),
        new("src/CompanySuite.Application/Recruitment/RecruitmentInput.cs", 4),
        new("src/CompanySuite.Application/Recruitment/CandidateRules.cs", 4),
        new("src/CompanySuite.Web/Pages/Recruitment/Index.cshtml", 4),
        new("src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", 4),
        new("tests/CompanySuite.Tests/CandidateRulesTests.cs", 4),

        new("src/CompanySuite.Domain/Assets/CompanyAsset.cs", 5),
        new("src/CompanySuite.Application/Assets/CompanyAssetInput.cs", 5),
        new("src/CompanySuite.Application/Assets/AssetRules.cs", 5),
        new("src/CompanySuite.Web/Pages/Assets/Index.cshtml", 5),
        new("src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", 5),
        new("tests/CompanySuite.Tests/AssetRulesTests.cs", 5),

        new("src/CompanySuite.Domain/Purchasing/PurchaseRequest.cs", 6),
        new("src/CompanySuite.Application/Purchasing/PurchaseRequestInput.cs", 6),
        new("src/CompanySuite.Application/Purchasing/PurchaseRules.cs", 6),
        new("src/CompanySuite.Web/Pages/Purchases/Index.cshtml", 6),
        new("src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", 6),
        new("tests/CompanySuite.Tests/PurchaseRulesTests.cs", 6),

        new("src/CompanySuite.Domain/Documents/PolicyDocument.cs", 7),
        new("src/CompanySuite.Application/Documents/PolicyUploadInput.cs", 7),
        new("src/CompanySuite.Application/Documents/PolicyFileRules.cs", 7),
        new("src/CompanySuite.Web/Pages/Policies/Index.cshtml", 7),
        new("src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", 7),
        new("src/CompanySuite.Web/PrivatePolicies/.gitkeep", 7),
        new("tests/CompanySuite.Tests/PolicyFileRulesTests.cs", 7),

        new("src/CompanySuite.Domain/Operations/WorkOrder.cs", 8),
        new("src/CompanySuite.Domain/Operations/InventoryItem.cs", 8),
        new("src/CompanySuite.Domain/Operations/WorkOrderPart.cs", 8),
        new("src/CompanySuite.Application/Operations/OperationsInputs.cs", 8),
        new("src/CompanySuite.Application/Operations/WorkOrderRules.cs", 8),
        new("src/CompanySuite.Application/Operations/IInventoryService.cs", 8),
        new("src/CompanySuite.Infrastructure/Services/InventoryService.cs", 8),
        new("src/CompanySuite.Web/Pages/Operations/Index.cshtml", 8),
        new("src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", 8),
        new("tests/CompanySuite.Tests/WorkOrderRulesTests.cs", 8),

        new("src/CompanySuite.Domain/Shared/AuditEvent.cs", 9),
        new("src/CompanySuite.Application/Shared/IAuditService.cs", 9),
        new("src/CompanySuite.Application/Shared/AuditRules.cs", 9),
        new("src/CompanySuite.Infrastructure/Services/AuditService.cs", 9),
        new("src/CompanySuite.Web/Pages/Approvals/Index.cshtml", 9),
        new("src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", 9),
        new("tests/CompanySuite.Tests/AuditRulesTests.cs", 9),

        new("src/CompanySuite.Application/Shared/DashboardSummary.cs", 10),
        new("src/CompanySuite.Web/Pages/Dashboard/Index.cshtml", 10),
        new("src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", 10),
    };

    public static List<CompanySuiteTreeRow> ForProject(int project)
    {
        var rows = new List<CompanySuiteTreeRow>();
        var folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in Files.Where(f => f.AddedIn <= project))
        {
            var parts = file.Path.Split('/');
            for (var i = 1; i < parts.Length; i++)
            {
                folders.Add(string.Join('/', parts.Take(i)) + "/");
            }
        }

        foreach (var folder in folders)
            rows.Add(new CompanySuiteTreeRow(folder, folder.Count(c => c == '/') - 1, "folder"));

        foreach (var file in Files.Where(f => f.AddedIn <= project))
        {
            var state = file.AddedIn == project
                ? "new"
                : (file.EditedIn?.Contains(project) == true ? "edit" : "existing");
            rows.Add(new CompanySuiteTreeRow(file.Path, file.Path.Count(c => c == '/'), state));
        }

        return rows.OrderBy(r => r.Label, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
