namespace CSharpMasteryHub.Pages.CompanySuite;

public static partial class CompanySuiteContent
{
    private static List<CompanySuiteStep> Project4() => new()
    {
        S("Start JobOpening", "NEW FILE: src/CompanySuite.Domain/Recruitment/JobOpening.cs (create the Recruitment folder).",
          "An opening is the job the company is hiring for.",
          "src/CompanySuite.Domain/Recruitment/JobOpening.cs", "csharp",
          """
          namespace CompanySuite.Domain.Recruitment;

          public class JobOpening
          {
          }
          """, true),
        S("Add opening columns", "Inside JobOpening.",
          "IsOpen lets HR close a job without deleting the candidates who applied to it.",
          "src/CompanySuite.Domain/Recruitment/JobOpening.cs", "csharp",
          """
              public int Id { get; set; }
              public string Title { get; set; } = "";
              public string Department { get; set; } = "HR";
              public bool IsOpen { get; set; } = true;
          }
          """),
        S("Start Candidate", "NEW FILE: src/CompanySuite.Domain/Recruitment/Candidate.cs.",
          "Each candidate belongs to one job opening.",
          "src/CompanySuite.Domain/Recruitment/Candidate.cs", "csharp",
          """
          namespace CompanySuite.Domain.Recruitment;

          public class Candidate
          {
          }
          """, true),
        S("Add candidate keys", "Inside Candidate.",
          "JobOpeningId is the foreign key; the navigation property gives access to the job title.",
          "src/CompanySuite.Domain/Recruitment/Candidate.cs", "csharp",
          """
              public int Id { get; set; }
              public int JobOpeningId { get; set; }
              public JobOpening? JobOpening { get; set; }
          """),
        S("Add contact and status", "Finish Candidate.",
          "Status starts as New so the hiring steps begin at the beginning.",
          "src/CompanySuite.Domain/Recruitment/Candidate.cs", "csharp",
          """
              public string Name { get; set; } = "";
              public string Email { get; set; } = "";
              public string Status { get; set; } = "New";
          }
          """),
        S("Import Recruitment into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "Both new entity classes must be in scope before adding their DbSets.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Recruitment;"),
        S("Add both tables", "Inside CompanySuiteDbContext.",
          "Both records become tables in the same SQL Server database used by HR.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          """
              public DbSet<JobOpening> JobOpenings => Set<JobOpening>();
              public DbSet<Candidate> Candidates => Set<Candidate>();
          """),
        S("Create the migration", "Terminal at the solution folder.",
          "Describes the two new tables for SQL Server.",
          "Terminal", "shell",
          "dotnet ef migrations add AddRecruitment --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "Creates the tables without touching employees, leave, or timesheets.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start RecruitmentInput", "NEW FILE: src/CompanySuite.Application/Recruitment/RecruitmentInput.cs.",
          "Two small input classes keep opening fields and candidate fields separate.",
          "src/CompanySuite.Application/Recruitment/RecruitmentInput.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Application.Recruitment;
          """, true),
        S("Declare the JobInput class", "Under the namespace line.",
          "This input is bound only to the Add opening form.",
          "src/CompanySuite.Application/Recruitment/RecruitmentInput.cs", "csharp",
          """
          public class RecruitmentInput
          {
              public class JobInput
              {
          """),
        S("Add JobInput fields", "Inside JobInput.",
          "StringLength keeps the title and department column sizes predictable.",
          "src/CompanySuite.Application/Recruitment/RecruitmentInput.cs", "csharp",
          """
                  [Required, StringLength(80)] public string Title { get; set; } = "";
                  [Required, StringLength(40)] public string Department { get; set; } = "HR";
              }
          """),
        S("Declare CandidateInput", "Inside RecruitmentInput, under JobInput.",
          "The candidate form needs a job opening, a name, and an email address.",
          "src/CompanySuite.Application/Recruitment/RecruitmentInput.cs", "csharp",
          """
              public class CandidateInput
              {
          """),
        S("Add CandidateInput fields", "Finish CandidateInput and RecruitmentInput.",
          "[EmailAddress] checks the address shape before saving.",
          "src/CompanySuite.Application/Recruitment/RecruitmentInput.cs", "csharp",
          """
                  [Required] public int JobOpeningId { get; set; }
                  [Required, StringLength(100)] public string Name { get; set; } = "";
                  [Required, EmailAddress] public string Email { get; set; } = "";
              }
          }
          """),
        S("Start CandidateRules", "NEW FILE: src/CompanySuite.Application/Recruitment/CandidateRules.cs.",
          "A whitelist of statuses is shared by the page and its test.",
          "src/CompanySuite.Application/Recruitment/CandidateRules.cs", "csharp",
          """
          namespace CompanySuite.Application.Recruitment;

          public static class CandidateRules
          {
          }
          """, true),
        S("List the allowed statuses", "Inside CandidateRules.",
          "A fixed list stops a crafted POST from inventing a status such as Hacked.",
          "src/CompanySuite.Application/Recruitment/CandidateRules.cs", "csharp",
          "    public static readonly string[] AllowedStatuses = { \"New\", \"Interview\", \"Offer\", \"Hired\", \"Declined\" };"),
        S("Write the whitelist check", "Finish CandidateRules.",
          "Returns true only for the five real hiring steps.",
          "src/CompanySuite.Application/Recruitment/CandidateRules.cs", "csharp",
          """
              public static bool IsAllowed(string status) => AllowedStatuses.Contains(status);
          }
          """),
        S("Start the Recruitment PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs.",
          "Imports cover recruitment rules, entities, and Razor Pages.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Recruitment;
          using CompanySuite.Domain.Employees;
          using CompanySuite.Domain.Recruitment;
          """, true),
        S("Add the remaining imports", "Under those usings.",
          "SelectList fills dropdowns and EntityFrameworkCore loads related rows.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Infrastructure.Data;
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.AspNetCore.Mvc.Rendering;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel and its DB", "Below the usings.",
          "The namespace matches the Pages/Recruitment folder.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Recruitment;

          public class IndexModel : PageModel
          {
              private readonly CompanySuiteDbContext _db;
          """),
        S("Add the list fields", "Inside IndexModel.",
          "Openings and Candidates hold the table data; OpeningOptions fills the candidate dropdown.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
              public List<JobOpening> Openings { get; private set; } = new();
              public List<Candidate> Candidates { get; private set; } = new();
              public SelectList OpeningOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
          """),
        S("Bind two form models and inject DB", "Finish the top of IndexModel.",
          "Separate bound inputs mean each POST form only accepts its own fields.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
              [BindProperty] public RecruitmentInput.JobInput NewJob { get; set; } = new();
              [BindProperty] public RecruitmentInput.CandidateInput NewCandidate { get; set; } = new();
              public IndexModel(CompanySuiteDbContext db) => _db = db;
          """),
        S("Load the lists", "Inside IndexModel.",
          "Include gets each candidate's job title without a second query per row.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync() => await LoadPageAsync();

              private async Task LoadPageAsync()
              {
                  Openings = await _db.JobOpenings.OrderByDescending(j => j.CreatedUtc).ToListAsync();
                  Candidates = await _db.Candidates.Include(c => c.JobOpening).ToListAsync();
          """),
        S("Fill the open-jobs dropdown", "Finish LoadPageAsync.",
          "Closed jobs stay in history but cannot receive new candidates.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
                  OpeningOptions = new SelectList(Openings.Where(j => j.IsOpen),
                      nameof(JobOpening.Id), nameof(JobOpening.Title));
              }
          """),
        S("Start the add-job handler", "Inside IndexModel.",
          "Reload the page lists if validation fails so the user sees their error with current data.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAddJobAsync()
              {
                  if (!ModelState.IsValid) { await LoadPageAsync(); return Page(); }
          """),
        S("Save the new opening", "Finish OnPostAddJobAsync.",
          "RedirectToPage refreshes the list so the new opening appears once.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
                  _db.JobOpenings.Add(new JobOpening { Title = NewJob.Title, Department = NewJob.Department });
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the add-candidate handler", "Inside IndexModel, under OnPostAddJobAsync.",
          "Validate the form and reload the lists if anything is missing.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAddCandidateAsync()
              {
                  if (!ModelState.IsValid) { await LoadPageAsync(); return Page(); }
          """),
        S("Create the candidate row", "Continue OnPostAddCandidateAsync.",
          "New candidates always start with Status \"New\" from the entity default.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
                  _db.Candidates.Add(new Candidate
                  {
                      JobOpeningId = NewCandidate.JobOpeningId, Name = NewCandidate.Name, Email = NewCandidate.Email
                  });
          """),
        S("Save and close", "Finish OnPostAddCandidateAsync.",
          "SaveChangesAsync commits the insert; RedirectToPage refreshes the table.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the status handler", "Inside IndexModel.",
          "First reject any status outside the whitelist before touching the database.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostSetStatusAsync(int id, string status)
              {
                  if (!CandidateRules.IsAllowed(status)) return BadRequest();
                  var candidate = await _db.Candidates.FindAsync(id);
                  if (candidate is null) return NotFound();
          """),
        S("Guard against duplicate employees", "Continue OnPostSetStatusAsync.",
          "AnyAsync checks the Employees table so hiring the same person twice does not duplicate HR data.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
                  if (status == "Hired" && !await _db.Employees.AnyAsync(e => e.WorkEmail == candidate.Email))
                  {
          """),
        S("Split the candidate name", "Inside the Hired if block.",
          "Split(' ', 2) breaks the full name into at most two parts: first and last.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          "                      var parts = candidate.Name.Split(' ', 2);"),
        S("Add the new Employee row", "Inside the Hired if block, under the name split.",
          "The candidate's email becomes the employee's WorkEmail, connecting hiring to Project 1.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
                      _db.Employees.Add(new Employee
                      {
                          FirstName = parts[0], LastName = parts.Length > 1 ? parts[1] : "",
                          WorkEmail = candidate.Email, Department = "HR"
                      });
                  }
          """),
        S("Finish the status handler", "Finish the method and class.",
          "The Candidate row stays in history while the new Employee row joins Project 1's directory.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.cs", "csharp",
          """
                  candidate.Status = status;
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Recruitment Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Recruitment/Index.cshtml.",
          "@page and @model connect this view to IndexModel.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Recruitment and Onboarding</h1>
          """, true),
        S("Add the new-opening form", "Under the <h1>.",
          "asp-page-handler=\"AddJob\" routes this POST to OnPostAddJobAsync.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml", "razor",
          """
          <form method="post" asp-page-handler="AddJob">
              <input asp-for="NewJob.Title" placeholder="Job title" />
              <input asp-for="NewJob.Department" placeholder="Department" />
              <button type="submit">Add opening</button>
          </form>
          """),
        S("Add the new-candidate form", "Under the opening form.",
          "The dropdown only lists open jobs from OpeningOptions.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml", "razor",
          """
          <form method="post" asp-page-handler="AddCandidate">
              <select asp-for="NewCandidate.JobOpeningId" asp-items="Model.OpeningOptions"></select>
              <input asp-for="NewCandidate.Name" placeholder="Full name" />
              <input asp-for="NewCandidate.Email" placeholder="Email" />
              <button type="submit">Add candidate</button>
          </form>
          """),
        S("Start the candidates table", "Under the forms.",
          "@foreach renders one row per candidate.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml", "razor",
          """
          <table>
          @foreach (var candidate in Model.Candidates)
          {
              <tr><td>@candidate.Name</td><td>@candidate.JobOpening?.Title</td><td>@candidate.Status</td>
          """),
        S("Add status action buttons", "Finish the table loop.",
          "Each button sends its own whitelisted status value to OnPostSetStatusAsync.",
          "src/CompanySuite.Web/Pages/Recruitment/Index.cshtml", "razor",
          """
                  <td><form method="post" asp-page-handler="SetStatus" asp-route-id="@candidate.Id">
                      <button name="status" value="Interview">Interview</button>
                      <button name="status" value="Hired">Hire</button>
                  </form></td></tr>
          }
          </table>
          """),
        S("Start the status rule test", "NEW FILE: tests/CompanySuite.Tests/CandidateRulesTests.cs.",
          "Imports bring in CandidateRules and xUnit assertions.",
          "tests/CompanySuite.Tests/CandidateRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Recruitment;
          using Xunit;
          """, true),
        S("Write both assertions", "Inside the test class.",
          "Proves unknown statuses are refused and Hired is accepted.",
          "tests/CompanySuite.Tests/CandidateRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class CandidateRulesTests
          {
              [Fact] public void RejectsUnknownStatus() => Assert.False(CandidateRules.IsAllowed("Hacked"));
              [Fact] public void AllowsHired() => Assert.True(CandidateRules.IsAllowed("Hired"));
          }
          """)
    };

    private static List<CompanySuiteStep> Project5() => new()
    {
        S("Start CompanyAsset", "NEW FILE: src/CompanySuite.Domain/Assets/CompanyAsset.cs (create the Assets folder).",
          "The assignment link needs the Employee class from Domain.",
          "src/CompanySuite.Domain/Assets/CompanyAsset.cs", "csharp",
          """
          using CompanySuite.Domain.Employees;

          namespace CompanySuite.Domain.Assets;
          """, true),
        S("Declare CompanyAsset", "Under the namespace line.",
          "One row represents one physical item such as a laptop or phone.",
          "src/CompanySuite.Domain/Assets/CompanyAsset.cs", "csharp",
          """
          public class CompanyAsset
          {
          }
          """),
        S("Add identification and status", "Inside CompanyAsset.",
          "AssetTag is the printed label; Status starts Available until someone is assigned.",
          "src/CompanySuite.Domain/Assets/CompanyAsset.cs", "csharp",
          """
              public int Id { get; set; }
              public string AssetTag { get; set; } = "";
              public string Name { get; set; } = "";
              public string Status { get; set; } = "Available";
          """),
        S("Add the employee assignment link", "Finish CompanyAsset.",
          "int? is nullable because an available item has no assigned employee.",
          "src/CompanySuite.Domain/Assets/CompanyAsset.cs", "csharp",
          """
              public int? AssignedEmployeeId { get; set; }
              public Employee? AssignedEmployee { get; set; }
          }
          """),
        S("Import Assets and EF Core", "At the top of CompanySuiteDbContext.cs.",
          "ModelBuilder is needed for the unique index rule below.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          """
          using CompanySuite.Domain.Assets;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Add the CompanyAssets table", "Inside CompanySuiteDbContext.",
          "EF Core creates the table in the shared database.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public DbSet<CompanyAsset> CompanyAssets => Set<CompanyAsset>();"),
        S("Start OnModelCreating", "Inside CompanySuiteDbContext, after the DbSet properties.",
          "EF Core calls this method when building the database model.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          """
              protected override void OnModelCreating(ModelBuilder modelBuilder)
              {
                  base.OnModelCreating(modelBuilder);
          """),
        S("Make AssetTag unique", "Inside OnModelCreating, then close the method.",
          "SQL Server now refuses two assets with the same tag even if two staff submit at once.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          """
                  modelBuilder.Entity<CompanyAsset>().HasIndex(a => a.AssetTag).IsUnique();
              }
          """),
        S("Create the migration", "Terminal at the solution folder.",
          "Records the new table and unique index.",
          "Terminal", "shell",
          "dotnet ef migrations add AddCompanyAssets --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "Creates CompanyAssets and its unique index in SSMS.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start CompanyAssetInput", "NEW FILE: src/CompanySuite.Application/Assets/CompanyAssetInput.cs.",
          "Only the tag and name come from the form.",
          "src/CompanySuite.Application/Assets/CompanyAssetInput.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Application.Assets;
          """, true),
        S("Declare the input fields", "Under the namespace line.",
          "Status and AssignedEmployeeId are never accepted from the browser.",
          "src/CompanySuite.Application/Assets/CompanyAssetInput.cs", "csharp",
          """
          public class CompanyAssetInput
          {
              [Required, StringLength(30)] public string AssetTag { get; set; } = "";
              [Required, StringLength(100)] public string Name { get; set; } = "";
          }
          """),
        S("Start AssetRules", "NEW FILE: src/CompanySuite.Application/Assets/AssetRules.cs.",
          "A tiny shared rule keeps asset tags consistent everywhere.",
          "src/CompanySuite.Application/Assets/AssetRules.cs", "csharp",
          """
          namespace CompanySuite.Application.Assets;

          public static class AssetRules
          {
          }
          """, true),
        S("Normalize the tag", "Inside AssetRules and close the class.",
          "Uppercase and trim stop \"lap-001\" and \"LAP-001\" from becoming two tags.",
          "src/CompanySuite.Application/Assets/AssetRules.cs", "csharp",
          """
              public static string NormalizeTag(string tag) => tag.Trim().ToUpperInvariant();
          }
          """),
        S("Start the Assets PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs.",
          "Imports cover assets, employees, dropdowns, and EF Core.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Assets;
          using CompanySuite.Domain.Assets;
          using CompanySuite.Domain.Employees;
          """, true),
        S("Add the remaining imports", "Under those usings.",
          "These supply the database context, bind attributes, and SelectList.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Infrastructure.Data;
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.AspNetCore.Mvc.Rendering;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel and its fields", "Below the usings.",
          "The page needs the asset list and a dropdown of active employees from Project 1.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Assets;

          public class IndexModel : PageModel
          {
              private readonly CompanySuiteDbContext _db;
              public List<CompanyAsset> Assets { get; private set; } = new();
              public SelectList EmployeeOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
          """),
        S("Bind input and inject DB", "Finish the top of IndexModel.",
          "Message shows friendly errors such as a duplicate tag.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
              [BindProperty] public CompanyAssetInput Input { get; set; } = new();
              [TempData] public string? Message { get; set; }
              public IndexModel(CompanySuiteDbContext db) => _db = db;
          """),
        S("Load the asset list", "Inside IndexModel.",
          "Include shows the assigned employee's name from Project 1's Employees table.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync() => await LoadPageAsync();

              private async Task LoadPageAsync()
              {
                  Assets = await _db.CompanyAssets.Include(a => a.AssignedEmployee)
                      .OrderBy(a => a.AssetTag).ToListAsync();
          """),
        S("Load active employees", "Finish LoadPageAsync.",
          "Only active staff can be assigned company equipment.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
                  EmployeeOptions = new SelectList(await _db.Employees.Where(e => e.IsActive).ToListAsync(),
                      nameof(Employee.Id), nameof(Employee.LastName));
              }
          """),
        S("Start the add-asset handler", "Inside IndexModel.",
          "Normalize the tag before checking for duplicates so capitalization cannot sneak past.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAddAsync()
              {
                  if (!ModelState.IsValid) { await LoadPageAsync(); return Page(); }
                  var tag = AssetRules.NormalizeTag(Input.AssetTag);
                  if (await _db.CompanyAssets.AnyAsync(a => a.AssetTag == tag))
                  { Message = "That asset tag is already in use."; return RedirectToPage(); }
          """),
        S("Save the new asset", "Finish OnPostAddAsync.",
          "Status starts Available; SaveChangesAsync writes the row.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
                  _db.CompanyAssets.Add(new CompanyAsset { AssetTag = tag, Name = Input.Name });
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the assign handler", "Inside IndexModel.",
          "Only an Available asset may be assigned, so two people cannot get the same item.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAssignAsync(int id, int employeeId)
              {
                  var asset = await _db.CompanyAssets.FindAsync(id);
                  if (asset is null || asset.Status != "Available") return RedirectToPage();
          """),
        S("Save the assignment", "Finish OnPostAssignAsync.",
          "Set both the employee ID and status together, then save.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
                  asset.AssignedEmployeeId = employeeId;
                  asset.Status = "Assigned";
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the return handler", "Inside IndexModel, under OnPostAssignAsync.",
          "Find the asset and refuse the request if it does not exist.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostReturnAsync(int id)
              {
                  var asset = await _db.CompanyAssets.FindAsync(id);
                  if (asset is null) return NotFound();
          """),
        S("Clear the assignment", "Finish OnPostReturnAsync and the class.",
          "Clearing AssignedEmployeeId matters as much as setting Available; otherwise it still looks assigned.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml.cs", "csharp",
          """
                  asset.AssignedEmployeeId = null;
                  asset.Status = "Available";
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Assets Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Assets/Index.cshtml.",
          "@page and @model link the view to its PageModel.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Company Assets</h1>
          """, true),
        S("Add the new-asset form", "Under the <h1>.",
          "Only tag and name are posted; the server normalizes the tag.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
          @if (!string.IsNullOrEmpty(Model.Message)) { <p>@Model.Message</p> }
          <form method="post" asp-page-handler="Add">
              <input asp-for="Input.AssetTag" placeholder="Asset tag" />
          """),
        S("Finish the new-asset form", "Close the form.",
          "asp-page-handler=\"Add\" sends this form to OnPostAddAsync.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
              <input asp-for="Input.Name" placeholder="Item name" />
              <button type="submit">Add asset</button>
          </form>
          """),
        S("Start the asset table", "Under the form.",
          "@foreach prints each saved asset with its status and assigned employee.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
          <table>
          @foreach (var asset in Model.Assets)
          {
              <tr><td>@asset.AssetTag</td><td>@asset.Name</td><td>@asset.Status</td>
              <td>@asset.AssignedEmployee?.LastName</td><td>
          """),
        S("Check whether an asset is Available", "Inside the @foreach loop in Index.cshtml.",
          "Only Available assets may be assigned to an employee.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
              @if (asset.Status == "Available")
              {
                  <form method="post" asp-page-handler="Assign" asp-route-id="@asset.Id">
          """),
        S("Add the assign dropdown and button", "Continue inside the if block.",
          "EmployeeOptions lists active staff; asp-route-id sends the asset's Id.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
                      <select name="employeeId" asp-items="Model.EmployeeOptions"></select>
                      <button type="submit">Assign</button>
                  </form>
              }
          """),
        S("Show Return for assigned items", "After the if block inside the loop.",
          "Assigned assets show Return instead, so the two states never conflict.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
              else
              {
                  <form method="post" asp-page-handler="Return" asp-route-id="@asset.Id"><button>Return</button></form>
              }
          """),
        S("Close the row and table", "Finish the @foreach loop.",
          "Each closing tag ends the table cell, row, loop, and table.",
          "src/CompanySuite.Web/Pages/Assets/Index.cshtml", "razor",
          """
              </td></tr>
          }
          </table>
          """),
        S("Start the tag normalization test", "NEW FILE: tests/CompanySuite.Tests/AssetRulesTests.cs.",
          "Imports bring in the rule and xUnit.",
          "tests/CompanySuite.Tests/AssetRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Assets;
          using Xunit;
          """, true),
        S("Assert tag cleanup", "Inside the test class.",
          "Extra spaces and lowercase letters must not create duplicate tags.",
          "tests/CompanySuite.Tests/AssetRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class AssetRulesTests
          {
              [Fact] public void TrimsAndUppercases()
                  => Assert.Equal("LAP-001", AssetRules.NormalizeTag("  lap-001 "));
          }
          """)
    };

    private static List<CompanySuiteStep> Project6() => new()
    {
        S("Start PurchaseRequest", "NEW FILE: src/CompanySuite.Domain/Purchasing/PurchaseRequest.cs.",
          "The requester link needs Employee from Domain.",
          "src/CompanySuite.Domain/Purchasing/PurchaseRequest.cs", "csharp",
          """
          using CompanySuite.Domain.Employees;

          namespace CompanySuite.Domain.Purchasing;
          """, true),
        S("Declare PurchaseRequest", "Under the namespace line.",
          "One row is one request for the company to buy something.",
          "src/CompanySuite.Domain/Purchasing/PurchaseRequest.cs", "csharp",
          """
          public class PurchaseRequest
          {
          }
          """),
        S("Add the requester link", "Inside PurchaseRequest.",
          "RequestedByEmployeeId records who asked; the navigation property loads their name.",
          "src/CompanySuite.Domain/Purchasing/PurchaseRequest.cs", "csharp",
          """
              public int Id { get; set; }
              public int RequestedByEmployeeId { get; set; }
              public Employee? RequestedByEmployee { get; set; }
          """),
        S("Add item and cost", "Inside PurchaseRequest, under the link.",
          "decimal avoids binary rounding errors that double causes with money.",
          "src/CompanySuite.Domain/Purchasing/PurchaseRequest.cs", "csharp",
          """
              public string ItemName { get; set; } = "";
              public decimal EstimatedCost { get; set; }
          """),
        S("Add reason and status", "Finish PurchaseRequest.",
          "Status starts Pending so a request cannot approve itself.",
          "src/CompanySuite.Domain/Purchasing/PurchaseRequest.cs", "csharp",
          """
              public string Reason { get; set; } = "";
              public string Status { get; set; } = "Pending";
              public string? DecisionNote { get; set; }
          }
          """),
        S("Import Purchasing into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "The DbSet needs PurchaseRequest in scope.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Purchasing;"),
        S("Add the PurchaseRequests table", "Inside CompanySuiteDbContext.",
          "Purchase history now lives in the same database as HR records.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();"),
        S("Create the migration", "Terminal at the solution folder.",
          "Describes the new purchase table.",
          "Terminal", "shell",
          "dotnet ef migrations add AddPurchaseRequests --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "Adds the table while keeping every earlier table.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start PurchaseRequestInput", "NEW FILE: src/CompanySuite.Application/Purchasing/PurchaseRequestInput.cs.",
          "DataAnnotations supplies Required and Range checks.",
          "src/CompanySuite.Application/Purchasing/PurchaseRequestInput.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Application.Purchasing;
          """, true),
        S("Add requester and item", "Inside PurchaseRequestInput.",
          "These two fields identify who wants what.",
          "src/CompanySuite.Application/Purchasing/PurchaseRequestInput.cs", "csharp",
          """
          public class PurchaseRequestInput
          {
              [Required] public int RequestedByEmployeeId { get; set; }
              [Required, StringLength(120)] public string ItemName { get; set; } = "";
          """),
        S("Add cost and reason", "Finish PurchaseRequestInput.",
          "Range(0.01, 100000) rejects zero or negative prices right at the form boundary.",
          "src/CompanySuite.Application/Purchasing/PurchaseRequestInput.cs", "csharp",
          """
              [Required, Range(0.01, 100000)] public decimal EstimatedCost { get; set; }
              [Required, StringLength(400)] public string Reason { get; set; } = "";
          }
          """),
        S("Start PurchaseRules", "NEW FILE: src/CompanySuite.Application/Purchasing/PurchaseRules.cs.",
          "One rule class is shared by the page and tests.",
          "src/CompanySuite.Application/Purchasing/PurchaseRules.cs", "csharp",
          """
          namespace CompanySuite.Application.Purchasing;

          public static class PurchaseRules
          {
          }
          """, true),
        S("Write the cost and decision rules", "Finish PurchaseRules.",
          "Only Approved or Declined are real decisions; cost must be positive.",
          "src/CompanySuite.Application/Purchasing/PurchaseRules.cs", "csharp",
          """
              public static bool IsValidCost(decimal cost) => cost > 0m;
              public static bool IsDecision(string decision) => decision is "Approved" or "Declined";
          }
          """),
        S("Start the Purchases PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs.",
          "Imports cover purchases, employees, dropdowns, and EF Core.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Purchasing;
          using CompanySuite.Domain.Employees;
          using CompanySuite.Domain.Purchasing;
          """, true),
        S("Add the remaining imports", "Under those usings.",
          "These provide PageModel, SelectList, and async EF Core methods.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Infrastructure.Data;
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.AspNetCore.Mvc.Rendering;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel and lists", "Below the usings.",
          "Requests holds saved purchases; EmployeeOptions fills the requester dropdown.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Purchases;

          public class IndexModel : PageModel
          {
              private readonly CompanySuiteDbContext _db;
              public List<PurchaseRequest> Requests { get; private set; } = new();
              public SelectList EmployeeOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
          """),
        S("Bind input and inject DB", "Finish the top of IndexModel.",
          "[BindProperty] fills Input from the create form.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
              [BindProperty] public PurchaseRequestInput Input { get; set; } = new();
              [TempData] public string? Message { get; set; }
              public IndexModel(CompanySuiteDbContext db) => _db = db;
          """),
        S("Load the purchase requests", "Inside IndexModel.",
          "Include brings the requester's name along so the page needs no extra query per row.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync() => await LoadPageAsync();

              private async Task LoadPageAsync()
              {
                  Requests = await _db.PurchaseRequests.Include(r => r.RequestedByEmployee)
                      .OrderByDescending(r => r.CreatedUtc).ToListAsync();
          """),
        S("Load active employees", "Finish LoadPageAsync.",
          "Only active staff can appear as requesters.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
                  EmployeeOptions = new SelectList(await _db.Employees.Where(e => e.IsActive).ToListAsync(),
                      nameof(Employee.Id), nameof(Employee.LastName));
              }
          """),
        S("Start the create handler", "Inside IndexModel.",
          "The server re-checks the cost rule before creating a row.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostCreateAsync()
              {
                  if (!PurchaseRules.IsValidCost(Input.EstimatedCost))
                      ModelState.AddModelError("Input.EstimatedCost", "Cost must be greater than zero.");
                  if (!ModelState.IsValid) { await LoadPageAsync(); return Page(); }
          """),
        S("Build the PurchaseRequest object", "Continue OnPostCreateAsync.",
          "Status is set to Pending on the server, never taken from the form.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
                  _db.PurchaseRequests.Add(new PurchaseRequest
                  {
                      RequestedByEmployeeId = Input.RequestedByEmployeeId, ItemName = Input.ItemName,
                      EstimatedCost = Input.EstimatedCost, Reason = Input.Reason, Status = "Pending"
                  });
          """),
        S("Save and close OnPostCreateAsync", "Finish OnPostCreateAsync.",
          "SaveChangesAsync sends the INSERT and RedirectToPage refreshes the list.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the decision handler", "Inside IndexModel.",
          "Reject any decision word other than Approved or Declined.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostDecideAsync(int id, string decision, string? decisionNote)
              {
                  if (!PurchaseRules.IsDecision(decision)) return BadRequest();
                  var request = await _db.PurchaseRequests.FindAsync(id);
                  if (request is null) return NotFound();
                  if (request.Status != "Pending") return RedirectToPage();
          """),
        S("Finish the decision handler", "Finish OnPostDecideAsync and the class.",
          "Only Pending requests can be decided, and the note explains why. Project 9 adds roles and an audit trail.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml.cs", "csharp",
          """
                  request.Status = decision;
                  request.DecisionNote = string.IsNullOrWhiteSpace(decisionNote) ? decision + " by admin." : decisionNote.Trim();
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Purchases Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Purchases/Index.cshtml.",
          "@page and @model link the view to IndexModel.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Purchase Requests</h1>
          """, true),
        S("Add the create form", "Under the <h1>.",
          "step=\"0.01\" lets the browser enter cents for the decimal cost.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml", "razor",
          """
          <form method="post" asp-page-handler="Create">
              <div asp-validation-summary="All"></div>
              <select asp-for="Input.RequestedByEmployeeId" asp-items="Model.EmployeeOptions"></select>
              <input asp-for="Input.ItemName" placeholder="Item" />
          """),
        S("Finish the create form", "Close the form.",
          "The submit button sends all four fields to OnPostCreateAsync.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml", "razor",
          """
              <input asp-for="Input.EstimatedCost" type="number" step="0.01" placeholder="Cost" />
              <input asp-for="Input.Reason" placeholder="Reason" />
              <button type="submit">Send request</button>
          </form>
          """),
        S("Start the requests table", "Under the form.",
          "ToString(\"C\") formats the decimal as local currency.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml", "razor",
          """
          <table>
          @foreach (var request in Model.Requests)
          {
              <tr><td>@request.ItemName</td><td>@request.EstimatedCost.ToString("C")</td>
              <td>@request.Status</td><td>@request.DecisionNote</td><td>
          """),
        S("Start the decision form", "Inside the @foreach loop.",
          "The form only appears while the request is Pending.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml", "razor",
          """
              @if (request.Status == "Pending")
              {
                  <form method="post" asp-page-handler="Decide" asp-route-id="@request.Id">
                      <input name="decisionNote" placeholder="Note" />
          """),
        S("Add decision buttons", "Inside the decision form.",
          "Each button's name/value sends Approved or Declined to OnPostDecideAsync.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml", "razor",
          """
                      <button name="decision" value="Approved">Approve</button>
                      <button name="decision" value="Declined">Decline</button>
                  </form>
              }
          """),
        S("Close the row and table", "Finish the @foreach loop.",
          "Ends the table cell, row, loop, and table.",
          "src/CompanySuite.Web/Pages/Purchases/Index.cshtml", "razor",
          """
              </td></tr>
          }
          </table>
          """),
        S("Start the purchase rules test", "NEW FILE: tests/CompanySuite.Tests/PurchaseRulesTests.cs.",
          "Imports bring in PurchaseRules and xUnit.",
          "tests/CompanySuite.Tests/PurchaseRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Purchasing;
          using Xunit;
          """, true),
        S("Write both assertions", "Inside the test class.",
          "Checks that free items and made-up decisions are refused.",
          "tests/CompanySuite.Tests/PurchaseRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class PurchaseRulesTests
          {
              [Fact] public void RejectsZeroCost() => Assert.False(PurchaseRules.IsValidCost(0m));
              [Fact] public void RejectsUnknownDecision() => Assert.False(PurchaseRules.IsDecision("Maybe"));
          }
          """)
    };

    private static List<CompanySuiteStep> Project7() => new()
    {
        S("Start PolicyDocument", "NEW FILE: src/CompanySuite.Domain/Documents/PolicyDocument.cs (create the Documents folder).",
          "SQL Server stores policy details and a random saved file name, never a public URL.",
          "src/CompanySuite.Domain/Documents/PolicyDocument.cs", "csharp",
          """
          namespace CompanySuite.Domain.Documents;

          public class PolicyDocument
          {
          }
          """, true),
        S("Add identity and version", "Inside PolicyDocument.",
          "Version and EffectiveOn help staff find which policy is current.",
          "src/CompanySuite.Domain/Documents/PolicyDocument.cs", "csharp",
          """
              public int Id { get; set; }
              public string Title { get; set; } = "";
              public string Version { get; set; } = "1.0";
              public DateOnly EffectiveOn { get; set; }
          """),
        S("Add the file names", "Finish PolicyDocument.",
          "StoredFileName is random and private; OriginalFileName is only for the download name.",
          "src/CompanySuite.Domain/Documents/PolicyDocument.cs", "csharp",
          """
              public string StoredFileName { get; set; } = "";
              public string OriginalFileName { get; set; } = "";
          }
          """),
        S("Import Documents into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "The DbSet needs PolicyDocument in scope.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Documents;"),
        S("Add the PolicyDocuments table", "Inside CompanySuiteDbContext.",
          "Every uploaded policy gets one row in CompanySuiteDb.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public DbSet<PolicyDocument> PolicyDocuments => Set<PolicyDocument>();"),
        S("Create the migration", "Terminal at the solution folder.",
          "Describes the new policy table.",
          "Terminal", "shell",
          "dotnet ef migrations add AddPolicyDocuments --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "Creates PolicyDocuments while keeping all other department tables.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start PolicyUploadInput", "NEW FILE: src/CompanySuite.Application/Documents/PolicyUploadInput.cs.",
          "Microsoft.AspNetCore.Http supplies IFormFile for uploaded files.",
          "src/CompanySuite.Application/Documents/PolicyUploadInput.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;
          using Microsoft.AspNetCore.Http;

          namespace CompanySuite.Application.Documents;
          """, true),
        S("Declare PolicyUploadInput", "Under the namespace line.",
          "The form carries policy details plus one PDF file.",
          "src/CompanySuite.Application/Documents/PolicyUploadInput.cs", "csharp",
          """
          public class PolicyUploadInput
          {
          }
          """),
        S("Add the details and file field", "Inside PolicyUploadInput.",
          "IFormFile? is nullable because the browser may submit no file; the server checks it.",
          "src/CompanySuite.Application/Documents/PolicyUploadInput.cs", "csharp",
          """
              [Required, StringLength(120)] public string Title { get; set; } = "";
              [Required, StringLength(20)] public string Version { get; set; } = "1.0";
              [Required] public DateOnly EffectiveOn { get; set; }
              public IFormFile? File { get; set; }
          }
          """),
        S("Start PolicyFileRules", "NEW FILE: src/CompanySuite.Application/Documents/PolicyFileRules.cs.",
          "Rules live in Application so both upload and tests use them.",
          "src/CompanySuite.Application/Documents/PolicyFileRules.cs", "csharp",
          """
          using Microsoft.AspNetCore.Http;

          namespace CompanySuite.Application.Documents;

          public static class PolicyFileRules
          {
          }
          """, true),
        S("Set the size limit and extension rule", "Inside PolicyFileRules.",
          "10 MB caps storage; OrdinalIgnoreCase accepts .pdf and .PDF.",
          "src/CompanySuite.Application/Documents/PolicyFileRules.cs", "csharp",
          """
              public const long MaxBytes = 10_000_000;
              public static bool HasPdfExtension(string name)
                  => Path.GetExtension(name).Equals(".pdf", StringComparison.OrdinalIgnoreCase);
          """),
        S("Start Validate", "Inside PolicyFileRules.",
          "Returns an error message string, or null when the file is safe.",
          "src/CompanySuite.Application/Documents/PolicyFileRules.cs", "csharp",
          """
              public static string? Validate(IFormFile? file)
              {
                  if (file is null || file.Length == 0) return "Choose a PDF file.";
          """),
        S("Check size and extension", "Continue Validate.",
          "Rejects oversized and non-PDF uploads before any file is written to disk.",
          "src/CompanySuite.Application/Documents/PolicyFileRules.cs", "csharp",
          """
                  if (file.Length > MaxBytes) return "The file must be 10 MB or smaller.";
                  if (!HasPdfExtension(file.FileName)) return "Only PDF files are allowed.";
                  return null;
              }
          }
          """),
        S("Start the Policies PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs.",
          "Imports cover uploads, policies, and the web host environment.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Documents;
          using CompanySuite.Domain.Documents;
          using CompanySuite.Infrastructure.Data;
          """, true),
        S("Add the remaining imports", "Under those usings.",
          "IWebHostEnvironment gives ContentRootPath so files can stay outside wwwroot.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
          using Microsoft.AspNetCore.Hosting;
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel and its services", "Below the usings.",
          "The namespace matches Pages/Policies; the two fields receive the DB and host environment.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Policies;

          public class IndexModel : PageModel
          {
              private readonly CompanySuiteDbContext _db;
              private readonly IWebHostEnvironment _env;
          """),
        S("Add the page fields", "Inside IndexModel.",
          "Policies holds the list; Input carries the uploaded form.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
              public List<PolicyDocument> Policies { get; private set; } = new();
              [BindProperty] public PolicyUploadInput Input { get; set; } = new();
          """),
        S("Inject DB and environment", "Finish the top of IndexModel.",
          "ASP.NET Core supplies both services when creating the page.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
              [TempData] public string? Message { get; set; }
              public IndexModel(CompanySuiteDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }
          """),
        S("Load the policy list", "Inside IndexModel.",
          "Newest effective dates first helps staff find the current policy.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync() => await LoadPageAsync();

              private async Task LoadPageAsync()
                  => Policies = await _db.PolicyDocuments.OrderByDescending(p => p.EffectiveOn).ToListAsync();
          """),
        S("Start the upload handler", "Inside IndexModel.",
          "Validate first, then write: never store a file you already know is invalid.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostUploadAsync()
              {
                  var error = PolicyFileRules.Validate(Input.File);
                  if (error is not null) ModelState.AddModelError("Input.File", error);
                  if (!ModelState.IsValid) { await LoadPageAsync(); return Page(); }
          """),
        S("Create the private folder", "Continue OnPostUploadAsync.",
          "PrivatePolicies sits beside wwwroot, so no direct URL can reach it.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
                  var folder = Path.Combine(_env.ContentRootPath, "PrivatePolicies");
                  Directory.CreateDirectory(folder);
          """),
        S("Give the file a random name", "Continue OnPostUploadAsync.",
          "Random names stop uploads from overwriting each other and cannot be guessed.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
                  var safeName = Path.GetRandomFileName() + ".pdf";
                  await using (var stream = new FileStream(Path.Combine(folder, safeName), FileMode.Create))
                      await Input.File!.CopyToAsync(stream);
          """),
        S("Build the PolicyDocument row", "Continue OnPostUploadAsync.",
          "Store the random private name and the original name separately.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
                  _db.PolicyDocuments.Add(new PolicyDocument
                  {
                      Title = Input.Title, Version = Input.Version, EffectiveOn = Input.EffectiveOn,
                      StoredFileName = safeName, OriginalFileName = Path.GetFileName(Input.File.FileName)
                  });
          """),
        S("Save and close OnPostUploadAsync", "Finish OnPostUploadAsync.",
          "SaveChangesAsync commits the row; RedirectToPage refreshes the policy list.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the download handler", "Inside IndexModel.",
          "Downloads go through this server action rather than a public folder.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnGetDownloadAsync(int id)
              {
                  var policy = await _db.PolicyDocuments.FindAsync(id);
                  if (policy is null) return NotFound();
          """),
        S("Stream the private PDF", "Finish OnGetDownloadAsync and the class.",
          "PhysicalFile reads the private file and sends it with the original name. Project 9 adds a role check.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml.cs", "csharp",
          """
                  var path = Path.Combine(_env.ContentRootPath, "PrivatePolicies", policy.StoredFileName);
                  if (!System.IO.File.Exists(path)) return NotFound();
                  return PhysicalFile(path, "application/pdf", policy.OriginalFileName);
              }
          }
          """),
        S("Start the Policies Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Policies/Index.cshtml.",
          "@page and @model link the view to IndexModel.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Company Policies</h1>
          """, true),
        S("Start the upload form", "Under the <h1>.",
          "enctype=\"multipart/form-data\" is required for the browser to send a file.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml", "razor",
          """
          <form method="post" asp-page-handler="Upload" enctype="multipart/form-data">
              <div asp-validation-summary="All"></div>
              <input asp-for="Input.Title" placeholder="Policy title" />
          """),
        S("Finish the upload form", "Close the form.",
          "accept=\".pdf\" filters the picker, but the server still checks the extension.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml", "razor",
          """
              <input asp-for="Input.Version" placeholder="Version" />
              <input asp-for="Input.EffectiveOn" type="date" />
              <input asp-for="Input.File" type="file" accept=".pdf" />
              <button type="submit">Upload policy</button>
          </form>
          """),
        S("Start the policies table", "At the bottom of Index.cshtml.",
          "@foreach renders one row per saved policy.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml", "razor",
          """
          <table>
          @foreach (var policy in Model.Policies)
          {
              <tr><td>@policy.Title</td><td>@policy.Version</td><td>@policy.EffectiveOn</td>
          """),
        S("Add the download link", "Finish the table loop.",
          "asp-page-handler=\"Download\" calls OnGetDownloadAsync with the policy Id.",
          "src/CompanySuite.Web/Pages/Policies/Index.cshtml", "razor",
          """
              <td><a asp-page-handler="Download" asp-route-id="@policy.Id">Download</a></td></tr>
          }
          </table>
          """),
        S("Start the file rule test", "NEW FILE: tests/CompanySuite.Tests/PolicyFileRulesTests.cs.",
          "Imports bring in PolicyFileRules and xUnit.",
          "tests/CompanySuite.Tests/PolicyFileRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Documents;
          using Xunit;
          """, true),
        S("Write both assertions", "Inside the test class.",
          "Confirms uppercase .PDF is accepted and executable files are refused.",
          "tests/CompanySuite.Tests/PolicyFileRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class PolicyFileRulesTests
          {
              [Fact] public void AcceptsPdf() => Assert.True(PolicyFileRules.HasPdfExtension("handbook.PDF"));
              [Fact] public void RejectsExe() => Assert.False(PolicyFileRules.HasPdfExtension("tool.exe"));
          }
          """)
    };
}
