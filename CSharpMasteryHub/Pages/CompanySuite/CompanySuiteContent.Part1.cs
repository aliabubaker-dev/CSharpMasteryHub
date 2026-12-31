namespace CSharpMasteryHub.Pages.CompanySuite;

public static partial class CompanySuiteContent
{
    private static List<CompanySuiteStep> Project1() => new()
    {
        S("Open Visual Studio", "Click the Visual Studio icon on the taskbar, or open Visual Studio from the Start menu.", "You need Visual Studio to create the solution, add the projects, and run the website.", "Visual Studio", "", ""),
        S("Choose the Blank Solution template", "In Visual Studio, choose File > New > Blank Solution.", "The Blank Solution template creates the CompanySuite.sln file that holds all ten projects.", "CompanySuite.sln", "", ""),
        S("Create the company database", "Run in a new query window in SSMS (SQL Server Management Studio).",
          "All ten projects save their data in this one database. Creating it first lets Visual Studio connect to a real SQL Server.",
          "SSMS — New Query", "sql",
          """
          CREATE DATABASE CompanySuiteDb;
          GO
          """, true),
        S("Make the solution folders", "Visual Studio → Create a new project → Blank Solution named CompanySuite, then add folders src and tests beside the .sln file.",
          "src holds the app projects and tests holds automatic checks. Separating them keeps the solution tidy.",
          "CompanySuite.sln", "shell",
          """
          CompanySuite.sln
          ├── src
          └── tests
          """, true),
        S("Add the Web project", "Terminal at the solution folder, or right-click src → Add → New Project.",
          "CompanySuite.Web is the website: it shows Razor Pages to the user.",
          "src/CompanySuite.Web", "shell",
          "dotnet new webapp -n CompanySuite.Web -o src/CompanySuite.Web", true),
        S("Add the Domain project", "Terminal at the solution folder.",
          "Domain describes company records such as Employee. It has no website or database code.",
          "src/CompanySuite.Domain", "shell",
          "dotnet new classlib -n CompanySuite.Domain -o src/CompanySuite.Domain", true),
        S("Add the Application project", "Terminal at the solution folder.",
          "Application holds form input models and business rules that both the website and tests can use.",
          "src/CompanySuite.Application", "shell",
          "dotnet new classlib -n CompanySuite.Application -o src/CompanySuite.Application", true),
        S("Add the Infrastructure project", "Terminal at the solution folder.",
          "Infrastructure holds the EF Core database context and services that talk to SQL Server.",
          "src/CompanySuite.Infrastructure", "shell",
          "dotnet new classlib -n CompanySuite.Infrastructure -o src/CompanySuite.Infrastructure", true),
        S("Add the Tests project", "Terminal at the solution folder.",
          "xUnit lets you check the business rules automatically without clicking through the website.",
          "tests/CompanySuite.Tests", "shell",
          "dotnet new xunit -n CompanySuite.Tests -o tests/CompanySuite.Tests", true),
        S("Give Domain no dependencies", "Check src/CompanySuite.Domain/CompanySuite.Domain.csproj — no project references needed.",
          "Domain is the centre of the solution. Keeping it free of web and database references means every other layer can use it.",
          "src/CompanySuite.Domain/CompanySuite.Domain.csproj", "csharp",
          "<Project Sdk=\"Microsoft.NET.Sdk\">"),
        S("Reference Domain from Application", "Terminal at the solution folder.",
          "Application rules work with Employee, so Application needs to know Domain's types.",
          "Terminal — project references", "shell",
          "dotnet add src/CompanySuite.Application reference src/CompanySuite.Domain"),
        S("Reference Domain from Infrastructure", "Terminal at the solution folder.",
          "The database context turns Domain classes into SQL Server tables.",
          "Terminal — project references", "shell",
          "dotnet add src/CompanySuite.Infrastructure reference src/CompanySuite.Domain"),
        S("Reference Application from Infrastructure", "Terminal at the solution folder.",
          "Infrastructure implements interfaces and rules declared in Application.",
          "Terminal — project references", "shell",
          "dotnet add src/CompanySuite.Infrastructure reference src/CompanySuite.Application"),
        S("Reference Infrastructure from Web", "Terminal at the solution folder.",
          "The website creates the DbContext from Infrastructure to read and save real rows.",
          "Terminal — project references", "shell",
          "dotnet add src/CompanySuite.Web reference src/CompanySuite.Infrastructure"),
        S("Reference Application from Tests", "Terminal at the solution folder.",
          "Tests call the rule classes in Application directly. They do not need the website.",
          "Terminal — project references", "shell",
          "dotnet add tests/CompanySuite.Tests reference src/CompanySuite.Application"),
        S("Install the SQL Server provider", "Terminal at the solution folder, targeting Infrastructure.",
          "This NuGet package gives EF Core the code it needs to speak to SQL Server.",
          "Terminal", "shell",
          "dotnet add src/CompanySuite.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer"),
        S("Install the EF Core design tools", "Terminal at the solution folder, targeting Web.",
          "The Design package lets the dotnet-ef command start your website to build migrations.",
          "Terminal", "shell",
          "dotnet add src/CompanySuite.Web package Microsoft.EntityFrameworkCore.Design"),
        S("Install the migration command", "Terminal at the solution folder.",
          "dotnet-ef is the command-line tool that writes migrations and applies them to SQL Server.",
          "Terminal", "shell",
          "dotnet tool install --global dotnet-ef"),
        S("Start the connection settings file", "NEW FILE: src/CompanySuite.Web/appsettings.Development.json (this file may already exist — add the key inside its braces).",
          "ASP.NET Core reads appsettings at startup, so the database address stays out of C# code.",
          "src/CompanySuite.Web/appsettings.Development.json", "json",
          """
          {
            "ConnectionStrings": {
          """, true),
        S("Add the SQL Server address", "Inside ConnectionStrings in appsettings.Development.json. Replace SQLEXPRESS with the server name shown in SSMS.",
          "Trusted_Connection uses your Windows login, so no password is stored in the project.",
          "src/CompanySuite.Web/appsettings.Development.json", "json",
          "\"CompanySuite\": \"Server=localhost\\SQLEXPRESS;Database=CompanySuiteDb;Trusted_Connection=True;TrustServerCertificate=True\""),
        S("Close the settings file", "At the end of appsettings.Development.json.",
          "Valid JSON needs these closing braces or the app cannot read the settings.",
          "src/CompanySuite.Web/appsettings.Development.json", "json",
          """
            }
          }
          """),
        S("Import Infrastructure Data", "At the very top of src/CompanySuite.Web/Program.cs.",
          "C# needs this using line before Program.cs can find CompanySuiteDbContext.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          "using CompanySuite.Infrastructure.Data;"),
        S("Import EF Core", "On the next line at the top of Program.cs.",
          "UseSqlServer lives in the Microsoft.EntityFrameworkCore namespace.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          "using Microsoft.EntityFrameworkCore;"),
        S("Register the database context", "In Program.cs right after var builder = WebApplication.CreateBuilder(args);.",
          "AddDbContext makes the database available wherever a Razor Page asks for it (dependency injection).",
          "src/CompanySuite.Web/Program.cs", "csharp",
          "builder.Services.AddDbContext<CompanySuiteDbContext>(options =>"),
        S("Point it at the connection string", "On the next line in Program.cs, directly under AddDbContext.",
          "GetConnectionString reads the CompanySuite address you wrote in appsettings.Development.json.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          "    options.UseSqlServer(builder.Configuration.GetConnectionString(\"CompanySuite\")));"),
        S("Start the DbContext file", "NEW FILE: src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs (create the Data folder).",
          "EF Core needs the namespace containing DbContext and ModelBuilder.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          """
          using Microsoft.EntityFrameworkCore;

          namespace CompanySuite.Infrastructure.Data;
          """, true),
        S("Declare the DbContext class", "Under the namespace line in CompanySuiteDbContext.cs.",
          "Deriving from DbContext turns this class into the bridge between C# objects and SQL Server.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          """
          public class CompanySuiteDbContext : DbContext
          {
          """),
        S("Add the constructor", "Inside the braces of CompanySuiteDbContext.",
          "EF Core passes the connection options into base(options) when it creates the context.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public CompanySuiteDbContext(DbContextOptions<CompanySuiteDbContext> options) : base(options) { }"),
        S("Close the DbContext class", "At the bottom of CompanySuiteDbContext.cs.",
          "Every opening brace needs a matching closing brace or the file will not compile.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "}"),
        S("Start the Employee file", "NEW FILE: src/CompanySuite.Domain/Employees/Employee.cs (create the Employees folder).",
          "DataAnnotations gives you [Required], [StringLength], and [EmailAddress] rules.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Domain.Employees;
          """, true),
        S("Declare the Employee class", "Under the namespace line in Employee.cs.",
          "Each property you add next becomes one column in the Employees table.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          """
          public class Employee
          {
          }
          """),
        S("Add the Id column", "Inside the Employee class, between its braces.",
          "EF Core makes int Id the primary key automatically. Every table row needs a unique key.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          "    public int Id { get; set; }"),
        S("Add FirstName", "Inside Employee, directly under Id.",
          "[Required] blocks empty names; StringLength(60) sets a sensible column size.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          """
              [Required, StringLength(60)]
              public string FirstName { get; set; } = "";
          """),
        S("Add LastName", "Inside Employee, directly under FirstName.",
          "The default empty string tells C# the property is always a real string, not null.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          """
              [Required, StringLength(60)]
              public string LastName { get; set; } = "";
          """),
        S("Add WorkEmail", "Inside Employee, under LastName.",
          "[EmailAddress] checks the shape of the address before saving.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          """
              [Required, EmailAddress]
              public string WorkEmail { get; set; } = "";
          """),
        S("Add Department", "Inside Employee, under WorkEmail.",
          "Department groups staff for later HR reports and starts with HR as a safe default.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          """
              [Required, StringLength(40)]
              public string Department { get; set; } = "HR";
          """),
        S("Add IsActive", "Inside Employee, under Department.",
          "A bool lets you keep former employees in history without showing them in active dropdowns.",
          "src/CompanySuite.Domain/Employees/Employee.cs", "csharp",
          "    public bool IsActive { get; set; } = true;"),
        S("Import Employee into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "The DbSet property below needs to know where the Employee class lives.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Employees;"),
        S("Expose the Employees table", "Inside CompanySuiteDbContext, above its closing brace.",
          "A DbSet tells EF Core to create an Employees table in SQL Server for this class.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public DbSet<Employee> Employees => Set<Employee>();"),
        S("Create the first migration", "Terminal at the solution folder.",
          "This writes the C# instructions that describe the first SQL Server table.",
          "Terminal", "shell",
          "dotnet ef migrations add FirstCompanyTables --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "database update runs those instructions on CompanySuiteDb. Check SSMS to see the Employees table.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start the EmployeeInput file", "NEW FILE: src/CompanySuite.Application/Employees/EmployeeInput.cs (create the Employees folder).",
          "A separate input class keeps form validation in the Application layer.",
          "src/CompanySuite.Application/Employees/EmployeeInput.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Application.Employees;
          """, true),
        S("Declare EmployeeInput", "Under the namespace line in EmployeeInput.cs.",
          "This form accepts only four fields, so a visitor cannot set Id or IsActive by posting extra values.",
          "src/CompanySuite.Application/Employees/EmployeeInput.cs", "csharp",
          """
          public class EmployeeInput
          {
          }
          """),
        S("Add the name fields", "Inside EmployeeInput.",
          "Each field repeats the same validation attributes used by the Employee table.",
          "src/CompanySuite.Application/Employees/EmployeeInput.cs", "csharp",
          """
              [Required, StringLength(60)] public string FirstName { get; set; } = "";
              [Required, StringLength(60)] public string LastName { get; set; } = "";
          """),
        S("Add the email and department fields", "Inside EmployeeInput, under LastName.",
          "These two fields finish the form input; the closing brace ends the class.",
          "src/CompanySuite.Application/Employees/EmployeeInput.cs", "csharp",
          """
              [Required, EmailAddress] public string WorkEmail { get; set; } = "";
              [Required, StringLength(40)] public string Department { get; set; } = "HR";
          }
          """),
        S("Start the Employees PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs.",
          "Razor Pages usings give you PageModel, BindProperty, and IActionResult.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Employees;
          using CompanySuite.Domain.Employees;
          using CompanySuite.Infrastructure.Data;
          """, true),
        S("Add the remaining imports", "Under those usings in Index.cshtml.cs.",
          "Mvc supplies validation attributes, and EntityFrameworkCore supplies ToListAsync and SaveChangesAsync.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel", "Under the usings in Index.cshtml.cs.",
          "The namespace matches the Pages/Employees folder used by Razor Pages routing.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Employees;

          public class IndexModel : PageModel
          {
          """),
        S("Hold the database and page data", "Inside IndexModel.",
          "_db is the database connection; Employees is the list the Razor page displays.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
              private readonly CompanySuiteDbContext _db;
              public List<Employee> Employees { get; private set; } = new();
          """),
        S("Bind the form input", "Inside IndexModel, under Employees.",
          "[BindProperty] fills NewEmployee from the POST form automatically.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          "    [BindProperty] public EmployeeInput NewEmployee { get; set; } = new();"),
        S("Inject the database", "Inside IndexModel, under NewEmployee.",
          "ASP.NET Core passes the registered DbContext into the constructor when the page is created.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          "    public IndexModel(CompanySuiteDbContext db) => _db = db;"),
        S("Load employees for the page", "Inside IndexModel, under the constructor.",
          "OnGetAsync runs when someone opens the page; OrderBy keeps the list in a steady order.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync()
              {
                  Employees = await _db.Employees.OrderBy(e => e.LastName).ToListAsync();
              }
          """),
        S("Start the save handler", "Inside IndexModel, under OnGetAsync.",
          "OnPostAsync handles form submissions that use method=\"post\".",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAsync()
              {
                  if (!ModelState.IsValid) return Page();
          """),
        S("Build the Employee object", "Inside OnPostAsync, under the validity check.",
          "Map only the four safe input fields into a new database entity.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
                  _db.Employees.Add(new Employee
                  {
                      FirstName = NewEmployee.FirstName, LastName = NewEmployee.LastName,
                      WorkEmail = NewEmployee.WorkEmail, Department = NewEmployee.Department
          """),
        S("Save and close the handler", "Finish OnPostAsync with these lines.",
          "Without SaveChangesAsync nothing is inserted; RedirectToPage avoids resubmitting on refresh.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml.cs", "csharp",
          """
                  });
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Employees/Index.cshtml.",
          "@page turns the file into a web page; @model connects it to the IndexModel you just wrote.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Employee Directory</h1>
          """, true),
        S("Start the form", "Under the <h1> in Index.cshtml.",
          "method=\"post\" sends typed values to OnPostAsync; the summary displays validation errors.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml", "razor",
          """
          <form method="post">
              <div asp-validation-summary="All"></div>
          """),
        S("Add the name inputs", "Inside the <form> in Index.cshtml.",
          "asp-for links each input to NewEmployee and shows its label and error message.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml", "razor",
          """
              <label asp-for="NewEmployee.FirstName">First name</label>
              <input asp-for="NewEmployee.FirstName" />
          """),
        S("Add the last, email, and department inputs", "Under the first name input in Index.cshtml.",
          "Every input maps to one property of EmployeeInput, never directly to Employee.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml", "razor",
          """
              <label asp-for="NewEmployee.LastName">Last name</label>
              <input asp-for="NewEmployee.LastName" />
              <label asp-for="NewEmployee.WorkEmail">Work email</label>
              <input asp-for="NewEmployee.WorkEmail" />
          """),
        S("Add department and submit", "Finish the <form> in Index.cshtml.",
          "The submit button POSTs the form; the closing tag ends it.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml", "razor",
          """
              <label asp-for="NewEmployee.Department">Department</label>
              <input asp-for="NewEmployee.Department" />
              <button type="submit">Add employee</button>
          </form>
          """),
        S("Loop over saved employees", "At the bottom of Index.cshtml.",
          "@foreach repeats the list item for every employee that OnGetAsync loaded.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml", "razor",
          """
          <ul>
          @foreach (var employee in Model.Employees)
          {
          """),
        S("Show each employee", "Inside the @foreach braces and close the list.",
          "@employee reads each property safely in Razor syntax.",
          "src/CompanySuite.Web/Pages/Employees/Index.cshtml", "razor",
          """
              <li>@employee.FirstName @employee.LastName — @employee.Department</li>
          }
          </ul>
          """)
    };

    private static List<CompanySuiteStep> Project2() => new()
    {
        S("Start the LeaveRequest file", "NEW FILE: src/CompanySuite.Domain/Leave/LeaveRequest.cs (create the Leave folder).",
          "The navigation property needs to know where Employee lives.",
          "src/CompanySuite.Domain/Leave/LeaveRequest.cs", "csharp",
          """
          using CompanySuite.Domain.Employees;

          namespace CompanySuite.Domain.Leave;
          """, true),
        S("Declare LeaveRequest", "Under the namespace line in LeaveRequest.cs.",
          "Each property will become a column in the LeaveRequests table.",
          "src/CompanySuite.Domain/Leave/LeaveRequest.cs", "csharp",
          """
          public class LeaveRequest
          {
          }
          """),
        S("Add the keys and employee link", "Inside LeaveRequest.",
          "EmployeeId is the foreign key; Employee? lets EF Core load the person's name with Include.",
          "src/CompanySuite.Domain/Leave/LeaveRequest.cs", "csharp",
          """
              public int Id { get; set; }
              public int EmployeeId { get; set; }
              public Employee? Employee { get; set; }
          """),
        S("Add the leave dates", "Inside LeaveRequest, under the employee link.",
          "DateOnly stores a calendar day with no time of day attached.",
          "src/CompanySuite.Domain/Leave/LeaveRequest.cs", "csharp",
          """
              public DateOnly StartDate { get; set; }
              public DateOnly EndDate { get; set; }
          """),
        S("Add reason and status", "Inside LeaveRequest, under the dates.",
          "Status starts as Pending so nobody mistakes a new request for an approved one.",
          "src/CompanySuite.Domain/Leave/LeaveRequest.cs", "csharp",
          """
              public string Reason { get; set; } = "";
              public string Status { get; set; } = "Pending";
          """),
        S("Add the timestamp", "As the last property inside LeaveRequest, then close the class.",
          "UtcNow records when the request arrived in a time-zone-independent way.",
          "src/CompanySuite.Domain/Leave/LeaveRequest.cs", "csharp",
          """
              public DateTime SubmittedUtc { get; set; } = DateTime.UtcNow;
          }
          """),
        S("Import Leave into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "The next DbSet line needs the LeaveRequest type.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Leave;"),
        S("Add the LeaveRequests table", "Inside CompanySuiteDbContext.",
          "EF Core now knows to create a LeaveRequests table in the existing database.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();"),
        S("Create the migration", "Terminal at the solution folder.",
          "A migration describes the new table as a set of safe SQL changes.",
          "Terminal", "shell",
          "dotnet ef migrations add AddLeaveRequests --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "database update adds the table in SSMS without erasing your employees.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start LeaveRequestInput", "NEW FILE: src/CompanySuite.Application/Leave/LeaveRequestInput.cs.",
          "Validation attributes come from DataAnnotations.",
          "src/CompanySuite.Application/Leave/LeaveRequestInput.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Application.Leave;
          """, true),
        S("Declare the input class", "Under the namespace line.",
          "Only these four values may arrive from the browser; Status and SubmittedUtc belong to the server.",
          "src/CompanySuite.Application/Leave/LeaveRequestInput.cs", "csharp",
          """
          public class LeaveRequestInput
          {
          }
          """),
        S("Add employee and start date", "Inside LeaveRequestInput.",
          "[Required] checks that an employee and a start date were chosen.",
          "src/CompanySuite.Application/Leave/LeaveRequestInput.cs", "csharp",
          """
              [Required] public int EmployeeId { get; set; }
              [Required] public DateOnly StartDate { get; set; }
          """),
        S("Add end date and reason", "Finish LeaveRequestInput.",
          "StringLength(300) keeps the reason column short and predictable.",
          "src/CompanySuite.Application/Leave/LeaveRequestInput.cs", "csharp",
          """
              [Required] public DateOnly EndDate { get; set; }
              [Required, StringLength(300)] public string Reason { get; set; } = "";
          }
          """),
        S("Start LeaveRequestRules", "NEW FILE: src/CompanySuite.Application/Leave/LeaveRequestRules.cs.",
          "A static rule class can be called by both the page and an xUnit test.",
          "src/CompanySuite.Application/Leave/LeaveRequestRules.cs", "csharp",
          """
          namespace CompanySuite.Application.Leave;

          public static class LeaveRequestRules
          {
          }
          """, true),
        S("Write the date rule", "Inside LeaveRequestRules.",
          "end >= start allows a single day off but rejects a backwards range.",
          "src/CompanySuite.Application/Leave/LeaveRequestRules.cs", "csharp",
          "    public static bool IsValidRange(DateOnly start, DateOnly end) => end >= start;"),
        S("Start the Leave PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs.",
          "These imports cover the database, the input model, and Razor Pages.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Leave;
          using CompanySuite.Domain.Employees;
          using CompanySuite.Domain.Leave;
          """, true),
        S("Add the MVC and EF imports", "Under those usings.",
          "Rendering supplies SelectList; EntityFrameworkCore supplies Include and ToListAsync.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Infrastructure.Data;
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.AspNetCore.Mvc.Rendering;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel", "Below the usings.",
          "The namespace matches the Pages/Leave folder.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Leave;

          public class IndexModel : PageModel
          {
          """),
        S("Add the page fields", "Inside IndexModel.",
          "Requests holds saved leave rows; EmployeeOptions fills the employee dropdown.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
              private readonly CompanySuiteDbContext _db;
              public List<LeaveRequest> Requests { get; private set; } = new();
              public SelectList EmployeeOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
          """),
        S("Bind the input and inject the DB", "Finish the top of IndexModel.",
          "[BindProperty] reads the POST form; the constructor receives the registered DbContext.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
              [BindProperty] public LeaveRequestInput Input { get; set; } = new();
              public IndexModel(CompanySuiteDbContext db) => _db = db;
          """),
        S("Load the request list", "Inside IndexModel, add the OnGet handler.",
          "Include(r => r.Employee) fetches the employee name in the same SQL query.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync() => await LoadPageAsync();

              private async Task LoadPageAsync()
              {
                  Requests = await _db.LeaveRequests.Include(r => r.Employee)
                      .OrderByDescending(r => r.SubmittedUtc).ToListAsync();
          """),
        S("Load active employees for the dropdown", "Finish LoadPageAsync.",
          "Former employees (IsActive = false) should not appear in new leave requests.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
                  EmployeeOptions = new SelectList(
                      await _db.Employees.Where(e => e.IsActive).ToListAsync(),
                      nameof(Employee.Id), nameof(Employee.LastName));
              }
          """),
        S("Start the request handler", "Inside IndexModel, under LoadPageAsync.",
          "The server checks the date rule even if someone bypasses the browser.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAsync()
              {
                  if (!LeaveRequestRules.IsValidRange(Input.StartDate, Input.EndDate))
                      ModelState.AddModelError("Input.EndDate", "End date must be on or after the start date.");
          """),
        S("Create the LeaveRequest object", "Continue OnPostAsync, under the date error check.",
          "Status is forced to Pending here, never read from the form.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
                  if (!ModelState.IsValid) { await LoadPageAsync(); return Page(); }
                  _db.LeaveRequests.Add(new LeaveRequest
                  {
                      EmployeeId = Input.EmployeeId, StartDate = Input.StartDate,
                      EndDate = Input.EndDate, Reason = Input.Reason, Status = "Pending"
                  });
          """),
        S("Save and close OnPostAsync", "Finish OnPostAsync.",
          "SaveChangesAsync sends the INSERT; RedirectToPage avoids resubmitting on refresh.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the approve handler", "Inside IndexModel, under OnPostAsync.",
          "POST changes data; FindAsync loads the request from SQL Server.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostApproveAsync(int id)
              {
                  var request = await _db.LeaveRequests.FindAsync(id);
                  if (request is null) return NotFound();
          """),
        S("Approve only once", "Finish OnPostApproveAsync and the class.",
          "Checking Status == \"Pending\" stops the same request from being approved twice.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml.cs", "csharp",
          """
                  if (request.Status == "Pending") { request.Status = "Approved"; await _db.SaveChangesAsync(); }
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Leave Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Leave/Index.cshtml.",
          "@page and @model connect this view to the IndexModel above.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Leave Requests</h1>
          """, true),
        S("Start the request form", "Under the <h1>.",
          "method=\"post\" sends the new request to OnPostAsync.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml", "razor",
          """
          <form method="post">
              <div asp-validation-summary="All"></div>
          """),
        S("Add the employee and dates", "Inside the <form>.",
          "asp-items fills the dropdown from EmployeeOptions; type=\"date\" shows a date picker.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml", "razor",
          """
              <label asp-for="Input.EmployeeId">Employee</label>
              <select asp-for="Input.EmployeeId" asp-items="Model.EmployeeOptions"></select>
              <label asp-for="Input.StartDate">Start date</label>
              <input asp-for="Input.StartDate" type="date" />
          """),
        S("Add end date, reason, and submit", "Finish the <form>.",
          "The button POSTs all four input values to the server.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml", "razor",
          """
              <label asp-for="Input.EndDate">End date</label>
              <input asp-for="Input.EndDate" type="date" />
              <label asp-for="Input.Reason">Reason</label>
              <input asp-for="Input.Reason" />
              <button type="submit">Send request</button>
          </form>
          """),
        S("Start the requests table", "Under the form.",
          "@foreach renders one table row for each saved leave request.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml", "razor",
          """
          <table>
          @foreach (var request in Model.Requests)
          {
              <tr><td>@request.Employee?.LastName</td><td>@request.StartDate — @request.EndDate</td><td>@request.Status</td>
          """),
        S("Add the conditional Approve button", "Finish the table loop.",
          "The Approve form only appears while Status is Pending; asp-page-handler calls OnPostApproveAsync.",
          "src/CompanySuite.Web/Pages/Leave/Index.cshtml", "razor",
          """
                  <td>@if (request.Status == "Pending")
                  {
                      <form method="post" asp-page-handler="Approve" asp-route-id="@request.Id"><button>Approve</button></form>
                  }</td></tr>
          }
          </table>
          """),
        S("Start the date rule test", "NEW FILE: tests/CompanySuite.Tests/LeaveRequestRulesTests.cs.",
          "Xunit supplies [Fact] and Assert; Application supplies the rule.",
          "tests/CompanySuite.Tests/LeaveRequestRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Leave;
          using Xunit;
          """, true),
        S("Assert the invalid range is rejected", "Inside the test class.",
          "A test proves the rule rejects an end date before the start date.",
          "tests/CompanySuite.Tests/LeaveRequestRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class LeaveRequestRulesTests
          {
              [Fact] public void RejectsEndBeforeStart()
                  => Assert.False(LeaveRequestRules.IsValidRange(new DateOnly(2026, 5, 10), new DateOnly(2026, 5, 9)));
          """),
        S("Assert a single day is allowed", "Finish the test class.",
          "One day off has equal start and end dates, which must be accepted.",
          "tests/CompanySuite.Tests/LeaveRequestRulesTests.cs", "csharp",
          """
              [Fact] public void AllowsSingleDay()
                  => Assert.True(LeaveRequestRules.IsValidRange(new DateOnly(2026, 5, 10), new DateOnly(2026, 5, 10)));
          }
          """)
    };

    private static List<CompanySuiteStep> Project3() => new()
    {
        S("Start the TimeEntry file", "NEW FILE: src/CompanySuite.Domain/Attendance/TimeEntry.cs.",
          "The employee link needs the Employee class from Domain.",
          "src/CompanySuite.Domain/Attendance/TimeEntry.cs", "csharp",
          """
          using CompanySuite.Domain.Employees;

          namespace CompanySuite.Domain.Attendance;
          """, true),
        S("Declare TimeEntry", "Under the namespace line.",
          "One row represents one employee's work interval on one date.",
          "src/CompanySuite.Domain/Attendance/TimeEntry.cs", "csharp",
          """
          public class TimeEntry
          {
          }
          """),
        S("Add keys and employee link", "Inside TimeEntry.",
          "EmployeeId links to Employees; the nullable navigation property lets Include load the name.",
          "src/CompanySuite.Domain/Attendance/TimeEntry.cs", "csharp",
          """
              public int Id { get; set; }
              public int EmployeeId { get; set; }
              public Employee? Employee { get; set; }
          """),
        S("Add date and times", "Finish TimeEntry.",
          "TimeOnly stores clock times without a date, which pairs cleanly with WorkDate.",
          "src/CompanySuite.Domain/Attendance/TimeEntry.cs", "csharp",
          """
              public DateOnly WorkDate { get; set; }
              public TimeOnly StartedAt { get; set; }
              public TimeOnly EndedAt { get; set; }
          }
          """),
        S("Import Attendance into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "The DbSet property needs the TimeEntry type in scope.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Attendance;"),
        S("Add the TimeEntries table", "Inside CompanySuiteDbContext.",
          "EF Core creates the TimeEntries table in your shared CompanySuiteDb.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();"),
        S("Create the migration", "Terminal at the solution folder.",
          "Describes the new table without changing existing tables.",
          "Terminal", "shell",
          "dotnet ef migrations add AddTimeEntries --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "Adds the TimeEntries table in SSMS.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start TimeEntryInput", "NEW FILE: src/CompanySuite.Application/Attendance/TimeEntryInput.cs.",
          "Validation attributes guard the form entries.",
          "src/CompanySuite.Application/Attendance/TimeEntryInput.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Application.Attendance;
          """, true),
        S("Declare TimeEntryInput", "Under the namespace line.",
          "Only these four values are accepted from the form; the Id comes from SQL Server.",
          "src/CompanySuite.Application/Attendance/TimeEntryInput.cs", "csharp",
          """
          public class TimeEntryInput
          {
          }
          """),
        S("Add the input fields", "Inside TimeEntryInput.",
          "Each [Required] field must be filled in before the form is accepted.",
          "src/CompanySuite.Application/Attendance/TimeEntryInput.cs", "csharp",
          """
              [Required] public int EmployeeId { get; set; }
              [Required] public DateOnly WorkDate { get; set; }
              [Required] public TimeOnly StartedAt { get; set; }
              [Required] public TimeOnly EndedAt { get; set; }
          }
          """),
        S("Start TimeEntryRules", "NEW FILE: src/CompanySuite.Application/Attendance/TimeEntryRules.cs.",
          "Rules belong in Application so the page and tests share one implementation.",
          "src/CompanySuite.Application/Attendance/TimeEntryRules.cs", "csharp",
          """
          using CompanySuite.Domain.Attendance;

          namespace CompanySuite.Application.Attendance;

          public static class TimeEntryRules
          {
          }
          """, true),
        S("Write the end-after-start rule", "Inside TimeEntryRules.",
          "EndedAt must be later than StartedAt, so zero or negative shifts are refused.",
          "src/CompanySuite.Application/Attendance/TimeEntryRules.cs", "csharp",
          "    public static bool IsValidTimes(TimeOnly start, TimeOnly end) => end > start;"),
        S("Write the hours total rule", "Inside TimeEntryRules, under IsValidTimes.",
          "Sum subtracts each start from its end and adds up all hours for the report.",
          "src/CompanySuite.Application/Attendance/TimeEntryRules.cs", "csharp",
          """
              public static double TotalHours(IEnumerable<TimeEntry> entries)
                  => entries.Sum(e => (e.EndedAt - e.StartedAt).TotalHours);
          }
          """),
        S("Start the Attendance PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs.",
          "Imports cover the rules, entities, dropdown, and async EF Core queries.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Attendance;
          using CompanySuite.Domain.Attendance;
          using CompanySuite.Domain.Employees;
          """, true),
        S("Add the remaining imports", "Under those usings.",
          "These namespaces provide the DbContext, PageModel, SelectList, and async query methods.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Infrastructure.Data;
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.AspNetCore.Mvc.Rendering;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel and its database", "Below the usings.",
          "The namespace matches the Pages/Attendance folder.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Attendance;

          public class IndexModel : PageModel
          {
              private readonly CompanySuiteDbContext _db;
          """),
        S("Add report fields", "Inside IndexModel.",
          "Entries is the filtered table, TotalHours is the report total, and From/To are the selected dates.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
              public List<TimeEntry> Entries { get; private set; } = new();
              public double TotalHours { get; private set; }
              public DateOnly From { get; private set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(-7));
              public DateOnly To { get; private set; } = DateOnly.FromDateTime(DateTime.Today);
          """),
        S("Add the input and constructor", "Finish the top of IndexModel.",
          "The filter form uses query parameters, while the add form binds Input on POST.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
              public SelectList EmployeeOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
              [BindProperty] public TimeEntryInput Input { get; set; } = new();
              public IndexModel(CompanySuiteDbContext db) => _db = db;
          """),
        S("Start the filtered report query", "Inside IndexModel.",
          "GET query values override the default last-seven-days range.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync(int? employeeId, DateOnly? from, DateOnly? to)
              {
                  if (from.HasValue) From = from.Value;
                  if (to.HasValue) To = to.Value;
                  var query = _db.TimeEntries.Where(t => t.WorkDate >= From && t.WorkDate <= To);
          """),
        S("Filter by employee and load rows", "Continue OnGetAsync.",
          "Where runs in SQL Server; Include brings the employee name in the same query.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
                  if (employeeId.HasValue) query = query.Where(t => t.EmployeeId == employeeId.Value);
                  Entries = await query.Include(t => t.Employee).OrderBy(t => t.WorkDate).ToListAsync();
                  TotalHours = Math.Round(TimeEntryRules.TotalHours(Entries), 2);
          """),
        S("Fill the employee dropdown", "Finish OnGetAsync.",
          "Only active employees can have new time entries.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
                  EmployeeOptions = new SelectList(await _db.Employees.Where(e => e.IsActive).ToListAsync(),
                      nameof(Employee.Id), nameof(Employee.LastName));
              }
          """),
        S("Start the save handler", "Inside IndexModel.",
          "The server re-checks the time rule before inserting a row.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAsync()
              {
                  if (!TimeEntryRules.IsValidTimes(Input.StartedAt, Input.EndedAt))
                      ModelState.AddModelError("Input.EndedAt", "End time must be after start time.");
          """),
        S("Build the TimeEntry object", "Continue OnPostAsync, under the time error check.",
          "Copy the four safe input fields into a new entity.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
                  if (!ModelState.IsValid) return Page();
                  _db.TimeEntries.Add(new TimeEntry
                  {
                      EmployeeId = Input.EmployeeId, WorkDate = Input.WorkDate,
                      StartedAt = Input.StartedAt, EndedAt = Input.EndedAt
                  });
          """),
        S("Save and close OnPostAsync", "Finish OnPostAsync and the class.",
          "SaveChangesAsync commits the INSERT to SQL Server, then the page refreshes.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml.cs", "csharp",
          """
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Attendance Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Attendance/Index.cshtml.",
          "@page and @model connect the view to its PageModel.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Attendance and Timesheets</h1>
          """, true),
        S("Build the GET filter form", "Under the <h1>.",
          "method=\"get\" puts employeeId, from, and to in the URL so the report can be shared.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml", "razor",
          """
          <form method="get">
              <select name="employeeId" asp-items="Model.EmployeeOptions"><option value="">All employees</option></select>
              <input name="from" type="date" value='@Model.From.ToString("yyyy-MM-dd")' />
          """),
        S("Finish the filter form and total", "Continue the page.",
          "The empty option means no employee filter; TotalHours shows the calculated hours.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml", "razor",
          """
              <input name="to" type="date" value='@Model.To.ToString("yyyy-MM-dd")' />
              <button type="submit">Show report</button>
          </form>
          <p><strong>Total hours: @Model.TotalHours</strong></p>
          """),
        S("Start the entries table", "Under the filter form.",
          "@foreach repeats one row for each entry that matched the chosen range.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml", "razor",
          """
          <table>
          @foreach (var entry in Model.Entries)
          {
          """),
        S("Print each entry", "Inside the @foreach loop and close the table.",
          "@entry.Employee?.LastName uses ?. so a missing employee link does not crash the page.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml", "razor",
          """
              <tr><td>@entry.WorkDate</td><td>@entry.Employee?.LastName</td>
              <td>@entry.StartedAt</td><td>@entry.EndedAt</td></tr>
          }
          </table>
          """),
        S("Add the new-entry form", "At the bottom of Index.cshtml.",
          "method=\"post\" sends the four fields to OnPostAsync for validation and saving.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml", "razor",
          """
          <form method="post">
              <div asp-validation-summary="All"></div>
              <select asp-for="Input.EmployeeId" asp-items="Model.EmployeeOptions"></select>
              <input asp-for="Input.WorkDate" type="date" />
          """),
        S("Finish the new-entry form", "Close the form.",
          "type=\"time\" gives the browser a time picker for StartedAt and EndedAt.",
          "src/CompanySuite.Web/Pages/Attendance/Index.cshtml", "razor",
          """
              <input asp-for="Input.StartedAt" type="time" />
              <input asp-for="Input.EndedAt" type="time" />
              <button type="submit">Save entry</button>
          </form>
          """),
        S("Start the time rules test", "NEW FILE: tests/CompanySuite.Tests/TimeEntryRulesTests.cs.",
          "Application is already referenced by the test project.",
          "tests/CompanySuite.Tests/TimeEntryRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Attendance;
          using Xunit;
          """, true),
        S("Test invalid times", "Inside the test class.",
          "An end time earlier than the start time must be rejected.",
          "tests/CompanySuite.Tests/TimeEntryRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class TimeEntryRulesTests
          {
              [Fact] public void RejectsEndBeforeStart()
                  => Assert.False(TimeEntryRules.IsValidTimes(new TimeOnly(17, 0), new TimeOnly(9, 0)));
          """),
        S("Start the total hours test", "Finish the test class.",
          "Arrange one two-hour shift and assert TotalHours returns 2.",
          "tests/CompanySuite.Tests/TimeEntryRulesTests.cs", "csharp",
          """
              [Fact] public void CalculatesTwoHours()
              {
                  var e = new CompanySuite.Domain.Attendance.TimeEntry
                  { StartedAt = new TimeOnly(9, 0), EndedAt = new TimeOnly(11, 0) };
          """),
        S("Assert the total", "Close the test and class.",
          "Assert.Equal fails the test if the calculation drifts from 2 hours.",
          "tests/CompanySuite.Tests/TimeEntryRulesTests.cs", "csharp",
          """
                  Assert.Equal(2, TimeEntryRules.TotalHours(new[] { e }));
              }
          }
          """)
    };
}
