namespace CSharpMasteryHub.Pages.CompanySuite;

public static partial class CompanySuiteContent
{
    private static List<CompanySuiteStep> Project8() => new()
    {
        S("Start WorkOrder", "NEW FILE: src/CompanySuite.Domain/Operations/WorkOrder.cs (create the Operations folder).",
          "Every operations entity shares the same namespace.",
          "src/CompanySuite.Domain/Operations/WorkOrder.cs", "csharp",
          """
          namespace CompanySuite.Domain.Operations;

          public class WorkOrder
          {
          }
          """, true),
        S("Add WorkOrder columns", "Inside WorkOrder.",
          "One work order is one operations job; Status starts Open.",
          "src/CompanySuite.Domain/Operations/WorkOrder.cs", "csharp",
          """
              public int Id { get; set; }
              public string Title { get; set; } = "";
              public string Location { get; set; } = "";
              public string Status { get; set; } = "Open";
          }
          """),
        S("Start InventoryItem", "NEW FILE: src/CompanySuite.Domain/Operations/InventoryItem.cs.",
          "One row represents one part kept in stock.",
          "src/CompanySuite.Domain/Operations/InventoryItem.cs", "csharp",
          """
          namespace CompanySuite.Domain.Operations;

          public class InventoryItem
          {
          }
          """, true),
        S("Add InventoryItem columns", "Inside InventoryItem.",
          "QuantityOnHand is the current stock count that must never go below zero.",
          "src/CompanySuite.Domain/Operations/InventoryItem.cs", "csharp",
          """
              public int Id { get; set; }
              public string ItemCode { get; set; } = "";
              public string Name { get; set; } = "";
              public int QuantityOnHand { get; set; }
          }
          """),
        S("Start WorkOrderPart", "NEW FILE: src/CompanySuite.Domain/Operations/WorkOrderPart.cs.",
          "Keeps a history of part usage.",
          "src/CompanySuite.Domain/Operations/WorkOrderPart.cs", "csharp",
          """
          namespace CompanySuite.Domain.Operations;

          public class WorkOrderPart
          {
          }
          """, true),
        S("Add part usage columns", "Inside WorkOrderPart.",
          "WorkOrderId and InventoryItemId link the usage row to the job and the part.",
          "src/CompanySuite.Domain/Operations/WorkOrderPart.cs", "csharp",
          """
              public int Id { get; set; }
              public int WorkOrderId { get; set; }
              public int InventoryItemId { get; set; }
              public int QuantityUsed { get; set; }
          }
          """),
        S("Import Operations into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "The three DbSet properties need these types in scope.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Operations;"),
        S("Add the three tables", "Inside CompanySuiteDbContext.",
          "EF Core creates the operations tables in the shared database.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          """
              public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
              public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
              public DbSet<WorkOrderPart> WorkOrderParts => Set<WorkOrderPart>();
          """),
        S("Make ItemCode unique", "Inside the existing OnModelCreating method in CompanySuiteDbContext.",
          "A unique index stops two stock items from sharing the same code.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "        modelBuilder.Entity<InventoryItem>().HasIndex(i => i.ItemCode).IsUnique();"),
        S("Create the migration", "Terminal at the solution folder.",
          "Describes the three new tables and the unique index.",
          "Terminal", "shell",
          "dotnet ef migrations add AddOperations --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "Creates the operations tables in SSMS.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Start OperationsInputs", "NEW FILE: src/CompanySuite.Application/Operations/OperationsInputs.cs.",
          "Two small input classes keep job fields and stock fields apart.",
          "src/CompanySuite.Application/Operations/OperationsInputs.cs", "csharp",
          """
          using System.ComponentModel.DataAnnotations;

          namespace CompanySuite.Application.Operations;

          public class OperationsInputs
          {
          }
          """, true),
        S("Add WorkOrderInput", "Inside OperationsInputs.",
          "This input is bound only to the Add job form.",
          "src/CompanySuite.Application/Operations/OperationsInputs.cs", "csharp",
          """
              public class WorkOrderInput
              {
                  [Required, StringLength(120)] public string Title { get; set; } = "";
                  [Required, StringLength(80)] public string Location { get; set; } = "";
              }
          """),
        S("Add InventoryInput", "Inside OperationsInputs.",
          "This input is bound only to the Add item form.",
          "src/CompanySuite.Application/Operations/OperationsInputs.cs", "csharp",
          """
              public class InventoryInput
              {
                  [Required, StringLength(30)] public string ItemCode { get; set; } = "";
                  [Required, StringLength(100)] public string Name { get; set; } = "";
          """),
        S("Finish InventoryInput", "Close InventoryInput and OperationsInputs.",
          "Range(0, 100000) rejects negative starting stock.",
          "src/CompanySuite.Application/Operations/OperationsInputs.cs", "csharp",
          """
                  [Range(0, 100000)] public int QuantityOnHand { get; set; }
              }
          }
          """),
        S("Write the quantity rule", "NEW FILE: src/CompanySuite.Application/Operations/WorkOrderRules.cs.",
          "A shared rule rejects zero or negative part usage.",
          "src/CompanySuite.Application/Operations/WorkOrderRules.cs", "csharp",
          """
          namespace CompanySuite.Application.Operations;

          public static class WorkOrderRules
          {
              public static bool IsValidQuantity(int quantity) => quantity > 0;
          }
          """, true),
        S("Declare IInventoryService", "NEW FILE: src/CompanySuite.Application/Operations/IInventoryService.cs.",
          "The page calls this contract and does not need to know how the transaction works.",
          "src/CompanySuite.Application/Operations/IInventoryService.cs", "csharp",
          """
          namespace CompanySuite.Application.Operations;

          public interface IInventoryService
          {
              Task<bool> UsePartsAsync(int workOrderId, int inventoryItemId, int quantity);
          }
          """, true),
        S("Start InventoryService", "NEW FILE: src/CompanySuite.Infrastructure/Services/InventoryService.cs (create the Services folder).",
          "The implementation needs the contract, entities, and DbContext.",
          "src/CompanySuite.Infrastructure/Services/InventoryService.cs", "csharp",
          """
          using CompanySuite.Application.Operations;
          using CompanySuite.Domain.Operations;
          using CompanySuite.Infrastructure.Data;

          namespace CompanySuite.Infrastructure.Services;
          """, true),
        S("Declare the service class", "Under the namespace line.",
          "Primary constructor syntax injects the same DbContext used by the rest of the app.",
          "src/CompanySuite.Infrastructure/Services/InventoryService.cs", "csharp",
          """
          public class InventoryService(CompanySuiteDbContext db) : IInventoryService
          {
          }
          """),
        S("Start UsePartsAsync", "Inside InventoryService, replace the empty class body.",
          "A transaction makes stock, job status, and usage history succeed or roll back together.",
          "src/CompanySuite.Infrastructure/Services/InventoryService.cs", "csharp",
          """
              public async Task<bool> UsePartsAsync(int workOrderId, int inventoryItemId, int quantity)
              {
                  if (!WorkOrderRules.IsValidQuantity(quantity)) return false;
                  await using var transaction = await db.Database.BeginTransactionAsync();
          """),
        S("Load the job and the part", "Continue UsePartsAsync.",
          "FindAsync loads both rows so you can check stock before changing anything.",
          "src/CompanySuite.Infrastructure/Services/InventoryService.cs", "csharp",
          """
                  var order = await db.WorkOrders.FindAsync(workOrderId);
                  var item = await db.InventoryItems.FindAsync(inventoryItemId);
                  if (order is null || item is null || item.QuantityOnHand < quantity) return false;
          """),
        S("Change stock and job status", "Continue UsePartsAsync.",
          "If stock is enough, subtract the quantity and start the job.",
          "src/CompanySuite.Infrastructure/Services/InventoryService.cs", "csharp",
          """
                  item.QuantityOnHand -= quantity;
                  order.Status = "In Progress";
          """),
        S("Record the used parts", "Continue UsePartsAsync.",
          "A WorkOrderPart row leaves an audit of which part this job consumed.",
          "src/CompanySuite.Infrastructure/Services/InventoryService.cs", "csharp",
          """
                  db.WorkOrderParts.Add(new WorkOrderPart
                  { WorkOrderId = workOrderId, InventoryItemId = inventoryItemId, QuantityUsed = quantity });
          """),
        S("Commit the transaction", "Finish UsePartsAsync and the class.",
          "CommitAsync sends all three changes to SQL Server as one safe unit.",
          "src/CompanySuite.Infrastructure/Services/InventoryService.cs", "csharp",
          """
                  await db.SaveChangesAsync();
                  await transaction.CommitAsync();
                  return true;
              }
          }
          """),
        S("Import the service namespaces", "At the top of Program.cs.",
          "Program.cs needs to see both the interface and its implementation.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          """
          using CompanySuite.Application.Operations;
          using CompanySuite.Infrastructure.Services;
          """),
        S("Register the inventory service", "With the other builder.Services lines in Program.cs.",
          "AddScoped creates one InventoryService per web request and injects the DbContext.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          "builder.Services.AddScoped<IInventoryService, InventoryService>();"),
        S("Start the Operations PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs.",
          "Imports cover operations rules, entities, dropdowns, and EF Core.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Operations;
          using CompanySuite.Domain.Operations;
          using CompanySuite.Infrastructure.Data;
          """, true),
        S("Add the remaining imports", "Under those usings.",
          "Mvc and Rendering provide binding and SelectList.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.AspNetCore.Mvc.Rendering;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel and inject services", "Below the usings.",
          "The page uses _db for lists and _inventory for safe stock changes.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Operations;

          public class IndexModel : PageModel
          {
              private readonly CompanySuiteDbContext _db;
              private readonly IInventoryService _inventory;
          """),
        S("Add the list and dropdown fields", "Inside IndexModel.",
          "WorkOrders and Items appear on the page and in the two dropdowns.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
              public List<WorkOrder> WorkOrders { get; private set; } = new();
              public List<InventoryItem> Items { get; private set; } = new();
              public SelectList WorkOrderOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
              public SelectList ItemOptions { get; private set; } = new(Enumerable.Empty<SelectListItem>());
          """),
        S("Bind inputs and inject services", "Finish the top of IndexModel.",
          "ASP.NET Core passes both registered services into the constructor.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
              [BindProperty] public OperationsInputs.WorkOrderInput NewOrder { get; set; } = new();
              [BindProperty] public OperationsInputs.InventoryInput NewItem { get; set; } = new();
              [TempData] public string? Message { get; set; }
              public IndexModel(CompanySuiteDbContext db, IInventoryService inventory)
              { _db = db; _inventory = inventory; }
          """),
        S("Load jobs and items", "Inside IndexModel.",
          "LoadPageAsync refreshes both tables and both dropdowns after every POST.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync() => await LoadPageAsync();

              private async Task LoadPageAsync()
              {
                  WorkOrders = await _db.WorkOrders.OrderByDescending(w => w.Id).ToListAsync();
                  Items = await _db.InventoryItems.OrderBy(i => i.ItemCode).ToListAsync();
          """),
        S("Fill the dropdowns", "Finish LoadPageAsync.",
          "SelectList turns each list into options with Id as value and a readable label.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
                  WorkOrderOptions = new SelectList(WorkOrders, nameof(WorkOrder.Id), nameof(WorkOrder.Title));
                  ItemOptions = new SelectList(Items, nameof(InventoryItem.Id), nameof(InventoryItem.Name));
              }
          """),
        S("Add a work order", "Inside IndexModel.",
          "A new job starts with Status \"Open\" from the entity default.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAddOrderAsync()
              {
                  _db.WorkOrders.Add(new WorkOrder { Title = NewOrder.Title, Location = NewOrder.Location });
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the add-item handler", "Inside IndexModel.",
          "This POST handler adds a new stock item.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostAddItemAsync()
              {
          """),
        S("Build the InventoryItem object", "Continue OnPostAddItemAsync.",
          "Uppercase and trim the ItemCode so codes stay consistent and unique.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
                  _db.InventoryItems.Add(new InventoryItem
                  {
                      ItemCode = NewItem.ItemCode.Trim().ToUpperInvariant(), Name = NewItem.Name,
                      QuantityOnHand = NewItem.QuantityOnHand
                  });
          """),
        S("Save and close the add-item handler", "Finish OnPostAddItemAsync.",
          "SaveChangesAsync commits the INSERT and refreshes the page.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
                  await _db.SaveChangesAsync();
                  return RedirectToPage();
              }
          """),
        S("Start the use-parts handler", "Inside IndexModel.",
          "The page calls the service contract, not the transaction code directly.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostUsePartsAsync(int workOrderId, int inventoryItemId, int quantity)
              {
                  var ok = await _inventory.UsePartsAsync(workOrderId, inventoryItemId, quantity);
          """),
        S("Report the result", "Finish OnPostUsePartsAsync and the class.",
          "The bool result tells the user whether the transaction succeeded or stock was too low.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml.cs", "csharp",
          """
                  Message = ok ? "Parts recorded and stock updated." : "Not enough stock or invalid quantity.";
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Operations Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Operations/Index.cshtml.",
          "@page and @model link the view to IndexModel.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Work Orders and Inventory</h1>
          """, true),
        S("Add the new job form", "Under the <h1>.",
          "asp-page-handler=\"AddOrder\" routes to OnPostAddOrderAsync.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml", "razor",
          """
          @if (!string.IsNullOrEmpty(Model.Message)) { <p>@Model.Message</p> }
          <form method="post" asp-page-handler="AddOrder">
              <input asp-for="NewOrder.Title" placeholder="Job title" />
              <input asp-for="NewOrder.Location" placeholder="Location" />
              <button type="submit">Add job</button>
          </form>
          """),
        S("Add the new item form", "Under the job form.",
          "type=\"number\" gives an integer input for the starting stock.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml", "razor",
          """
          <form method="post" asp-page-handler="AddItem">
              <input asp-for="NewItem.ItemCode" placeholder="Item code" />
              <input asp-for="NewItem.Name" placeholder="Part name" />
              <input asp-for="NewItem.QuantityOnHand" type="number" />
              <button type="submit">Add item</button>
          </form>
          """),
        S("Add the use-parts form", "Under the item form.",
          "Both dropdowns come from LoadPageAsync; quantity is sent to the transaction service.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml", "razor",
          """
          <form method="post" asp-page-handler="UseParts">
              <select name="workOrderId" asp-items="Model.WorkOrderOptions"></select>
              <select name="inventoryItemId" asp-items="Model.ItemOptions"></select>
              <input name="quantity" type="number" value="1" />
              <button type="submit">Use parts</button>
          </form>
          """),
        S("Show current stock", "At the bottom of Index.cshtml.",
          "The list shows the live QuantityOnHand after each safe stock change.",
          "src/CompanySuite.Web/Pages/Operations/Index.cshtml", "razor",
          """
          <ul>
          @foreach (var item in Model.Items) { <li>@item.ItemCode — @item.Name: @item.QuantityOnHand in stock</li> }
          </ul>
          """),
        S("Start the quantity rule test", "NEW FILE: tests/CompanySuite.Tests/WorkOrderRulesTests.cs.",
          "Imports bring in WorkOrderRules and xUnit.",
          "tests/CompanySuite.Tests/WorkOrderRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Operations;
          using Xunit;
          """, true),
        S("Write both assertions", "Inside the test class.",
          "Proves zero usage is rejected and a positive quantity is allowed.",
          "tests/CompanySuite.Tests/WorkOrderRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class WorkOrderRulesTests
          {
              [Fact] public void RejectsZero() => Assert.False(WorkOrderRules.IsValidQuantity(0));
              [Fact] public void AllowsThree() => Assert.True(WorkOrderRules.IsValidQuantity(3));
          }
          """)
    };

    private static List<CompanySuiteStep> Project9() => new()
    {
        S("Start AuditEvent", "NEW FILE: src/CompanySuite.Domain/Shared/AuditEvent.cs (create the Shared folder).",
          "Shared holds records used by every department.",
          "src/CompanySuite.Domain/Shared/AuditEvent.cs", "csharp",
          """
          namespace CompanySuite.Domain.Shared;

          public class AuditEvent
          {
          }
          """, true),
        S("Add the area and record columns", "Inside AuditEvent.",
          "Area names the department (such as Purchases) and RecordId points to the changed row.",
          "src/CompanySuite.Domain/Shared/AuditEvent.cs", "csharp",
          """
              public int Id { get; set; }
              public string Area { get; set; } = "";
              public int RecordId { get; set; }
          """),
        S("Add the action, actor, and time", "Finish AuditEvent.",
          "These three columns answer what happened, who did it, and when.",
          "src/CompanySuite.Domain/Shared/AuditEvent.cs", "csharp",
          """
              public string Action { get; set; } = "";
              public string ChangedBy { get; set; } = "";
              public DateTime ChangedUtc { get; set; } = DateTime.UtcNow;
          }
          """),
        S("Import Shared into the DbContext", "At the top of CompanySuiteDbContext.cs.",
          "The DbSet needs AuditEvent in scope.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "using CompanySuite.Domain.Shared;"),
        S("Add the AuditEvents table", "Inside CompanySuiteDbContext.",
          "History is stored in the same database as the requests it describes.",
          "src/CompanySuite.Infrastructure/Data/CompanySuiteDbContext.cs", "csharp",
          "    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();"),
        S("Create the migration", "Terminal at the solution folder.",
          "Describes the new audit table.",
          "Terminal", "shell",
          "dotnet ef migrations add AddAuditEvents --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Apply the migration", "Terminal at the solution folder.",
          "Creates AuditEvents without changing earlier data.",
          "Terminal", "shell",
          "dotnet ef database update --project src/CompanySuite.Infrastructure --startup-project src/CompanySuite.Web"),
        S("Declare IAuditService", "NEW FILE: src/CompanySuite.Application/Shared/IAuditService.cs (create the Shared folder).",
          "Pages call this interface instead of writing audit rows themselves.",
          "src/CompanySuite.Application/Shared/IAuditService.cs", "csharp",
          """
          namespace CompanySuite.Application.Shared;

          public interface IAuditService
          {
              Task RecordAsync(string area, int recordId, string action, string changedBy);
          }
          """, true),
        S("Write the decision whitelist", "NEW FILE: src/CompanySuite.Application/Shared/AuditRules.cs.",
          "Only Approved or Declined may enter the approval flow.",
          "src/CompanySuite.Application/Shared/AuditRules.cs", "csharp",
          """
          namespace CompanySuite.Application.Shared;

          public static class AuditRules
          {
              public static bool IsAllowedDecision(string decision) => decision is "Approved" or "Declined";
          }
          """, true),
        S("Start AuditService", "NEW FILE: src/CompanySuite.Infrastructure/Services/AuditService.cs.",
          "Imports bring in the contract, entity, and DbContext.",
          "src/CompanySuite.Infrastructure/Services/AuditService.cs", "csharp",
          """
          using CompanySuite.Application.Shared;
          using CompanySuite.Domain.Shared;
          using CompanySuite.Infrastructure.Data;
          """, true),
        S("Declare AuditService", "Under those usings.",
          "Sharing the same DbContext keeps a decision and its audit row in step.",
          "src/CompanySuite.Infrastructure/Services/AuditService.cs", "csharp",
          """
          namespace CompanySuite.Infrastructure.Services;

          public class AuditService(CompanySuiteDbContext db) : IAuditService
          {
          }
          """),
        S("Start RecordAsync", "Inside AuditService, replacing the empty class body.",
          "This method writes one history row for a decision.",
          "src/CompanySuite.Infrastructure/Services/AuditService.cs", "csharp",
          """
              public async Task RecordAsync(string area, int recordId, string action, string changedBy)
              {
          """),
        S("Build the AuditEvent object", "Continue RecordAsync.",
          "The fallback \"Unknown\" ensures the audit row always has a non-empty actor.",
          "src/CompanySuite.Infrastructure/Services/AuditService.cs", "csharp",
          """
                  db.AuditEvents.Add(new AuditEvent
                  {
                      Area = area, RecordId = recordId, Action = action,
                      ChangedBy = string.IsNullOrWhiteSpace(changedBy) ? "Unknown" : changedBy
                  });
          """),
        S("Save and close RecordAsync", "Finish RecordAsync and the class.",
          "SaveChangesAsync commits the audit row to SQL Server.",
          "src/CompanySuite.Infrastructure/Services/AuditService.cs", "csharp",
          """
                  await db.SaveChangesAsync();
              }
          }
          """),
        S("Import security namespaces", "At the top of Program.cs.",
          "These supply cookie authentication, authentication builders, and authorization.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          """
          using CompanySuite.Application.Shared;
          using CompanySuite.Infrastructure.Services;
          using Microsoft.AspNetCore.Authorization;
          """),
        S("Register the audit service", "With the other builder.Services lines in Program.cs.",
          "Approvals/Index.cshtml.cs asks for IAuditService in its constructor.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          "builder.Services.AddScoped<IAuditService, AuditService>();"),
        S("Add cookie authentication", "With the service registrations in Program.cs.",
          "Authentication finds out who signed in and points unauthenticated users to the login page.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          """
          builder.Services.AddAuthentication("CompanyCookie")
              .AddCookie("CompanyCookie", options => options.LoginPath = "/Account/Login");
          builder.Services.AddAuthorization();
          """),
        S("Add the security middleware", "In Program.cs after app.UseRouting().",
          "Order matters: authenticate the request before authorization checks run.",
          "src/CompanySuite.Web/Program.cs", "csharp",
          """
          app.UseAuthentication();
          app.UseAuthorization();
          """),
        S("Start the Approvals PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs.",
          "Imports cover audit, purchases, roles, and EF Core.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Shared;
          using CompanySuite.Domain.Purchasing;
          using CompanySuite.Domain.Shared;
          """, true),
        S("Add the remaining imports", "Under those usings.",
          "Authorization supplies [Authorize]; Mvc and RazorPages supply page handlers.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Infrastructure.Data;
          using Microsoft.AspNetCore.Authorization;
          using Microsoft.AspNetCore.Mvc;
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Protect the whole page", "Below the usings, before declaring the class.",
          "[Authorize(Roles = \"Manager,Admin\")] is enforced on the server, not by hiding buttons.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Approvals;

          [Authorize(Roles = "Manager,Admin")]
          public class IndexModel : PageModel
          {
          """),
        S("Inject DB and audit service", "Inside IndexModel.",
          "Both services come from ASP.NET Core's registered container.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
              private readonly CompanySuiteDbContext _db;
              private readonly IAuditService _audit;
              public List<PurchaseRequest> PendingRequests { get; private set; } = new();
              public List<AuditEvent> RecentEvents { get; private set; } = new();
          """),
        S("Finish the constructor", "Inside IndexModel, after RecentEvents.",
          "The constructor receives the database and the audit service.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          "    public IndexModel(CompanySuiteDbContext db, IAuditService audit) { _db = db; _audit = audit; }"),
        S("Load pending work", "Inside IndexModel.",
          "Only Pending requests need a manager's decision.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync() => await LoadPageAsync();

              private async Task LoadPageAsync()
              {
                  PendingRequests = await _db.PurchaseRequests
                      .Where(r => r.Status == "Pending").ToListAsync();
          """),
        S("Load recent audit history", "Finish LoadPageAsync.",
          "Take(20) keeps the history list short and fast.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
                  RecentEvents = await _db.AuditEvents
                      .OrderByDescending(e => e.ChangedUtc).Take(20).ToListAsync();
              }
          """),
        S("Start the decision handler", "Inside IndexModel.",
          "Check the whitelisted decision and load the request before changing anything.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
              public async Task<IActionResult> OnPostDecideAsync(int id, string decision, string? decisionNote)
              {
                  if (!AuditRules.IsAllowedDecision(decision)) return BadRequest();
                  var request = await _db.PurchaseRequests.FindAsync(id);
                  if (request is null) return NotFound();
                  if (request.Status != "Pending") return RedirectToPage();
          """),
        S("Set the status and note", "Continue OnPostDecideAsync.",
          "Only a Pending request can be changed, and the note records the reason.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
                  request.Status = decision;
                  request.DecisionNote = decisionNote?.Trim() ?? decision + " by manager.";
          """),
        S("Write the audit event", "Finish OnPostDecideAsync and the class.",
          "User.Identity?.Name comes from the signed-in account, never from a form field.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml.cs", "csharp",
          """
                  await _audit.RecordAsync("Purchases", request.Id, decision, User.Identity?.Name ?? "Unknown");
                  return RedirectToPage();
              }
          }
          """),
        S("Start the Approvals Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Approvals/Index.cshtml.",
          "@page and @model link the view to the role-protected PageModel.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Manager Approvals</h1>
          """, true),
        S("List pending requests", "Under the <h1>.",
          "@foreach shows only requests waiting for a decision.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml", "razor",
          """
          <table>
          @foreach (var request in Model.PendingRequests)
          {
              <tr><td>@request.ItemName</td><td>@request.EstimatedCost.ToString("C")</td><td>
          """),
        S("Start the decision form", "Inside the @foreach loop.",
          "asp-route-id identifies which purchase request is being decided.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml", "razor",
          """
                  <form method="post" asp-page-handler="Decide" asp-route-id="@request.Id">
                      <input name="decisionNote" placeholder="Note" />
          """),
        S("Add decision buttons and close", "Finish the form and table loop.",
          "Each button sends Approved or Declined to OnPostDecideAsync.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml", "razor",
          """
                      <button name="decision" value="Approved">Approve</button>
                      <button name="decision" value="Declined">Decline</button>
                  </form>
              </td></tr>
          }
          </table>
          """),
        S("Show the audit trail", "At the bottom of Index.cshtml.",
          "Managers can review who changed each request and when.",
          "src/CompanySuite.Web/Pages/Approvals/Index.cshtml", "razor",
          """
          <h2>Recent audit events</h2>
          <ul>
          @foreach (var item in Model.RecentEvents)
          { <li>@item.ChangedUtc — @item.Area #@item.RecordId: @item.Action by @item.ChangedBy</li> }
          </ul>
          """),
        S("Start the decision rule test", "NEW FILE: tests/CompanySuite.Tests/AuditRulesTests.cs.",
          "Imports bring in AuditRules and xUnit.",
          "tests/CompanySuite.Tests/AuditRulesTests.cs", "csharp",
          """
          using CompanySuite.Application.Shared;
          using Xunit;
          """, true),
        S("Write both assertions", "Inside the test class.",
          "Confirms only the two allowed decisions pass the rule.",
          "tests/CompanySuite.Tests/AuditRulesTests.cs", "csharp",
          """
          namespace CompanySuite.Tests;

          public class AuditRulesTests
          {
              [Fact] public void RejectsUnknown() => Assert.False(AuditRules.IsAllowedDecision("Skip"));
              [Fact] public void AllowsApproved() => Assert.True(AuditRules.IsAllowedDecision("Approved"));
          }
          """)
    };

    private static List<CompanySuiteStep> Project10() => new()
    {
        S("Start DashboardSummary", "NEW FILE: src/CompanySuite.Application/Shared/DashboardSummary.cs.",
          "A small container carries counts from the PageModel to the Razor page; no new table is needed.",
          "src/CompanySuite.Application/Shared/DashboardSummary.cs", "csharp",
          """
          namespace CompanySuite.Application.Shared;

          public class DashboardSummary
          {
          }
          """, true),
        S("Add the HR and Admin counts", "Inside DashboardSummary.",
          "Each property will hold one SQL count for HR or Administration.",
          "src/CompanySuite.Application/Shared/DashboardSummary.cs", "csharp",
          """
              public int ActiveEmployees { get; set; }
              public int PendingLeave { get; set; }
              public int PendingPurchases { get; set; }
              public int AvailableAssets { get; set; }
          """),
        S("Add the Operations counts", "Finish DashboardSummary.",
          "These two properties complete the six dashboard numbers.",
          "src/CompanySuite.Application/Shared/DashboardSummary.cs", "csharp",
          """
              public int OpenWorkOrders { get; set; }
              public int LowStockItems { get; set; }
          }
          """),
        S("Start the Dashboard PageModel", "NEW FILE: src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs.",
          "Imports cover the summary, audit events, the DbContext, and async counts.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
          using CompanySuite.Application.Shared;
          using CompanySuite.Domain.Shared;
          using CompanySuite.Infrastructure.Data;
          """, true),
        S("Add the Razor and EF imports", "Under those usings.",
          "RazorPages supplies PageModel; EntityFrameworkCore supplies CountAsync.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
          using Microsoft.AspNetCore.Mvc.RazorPages;
          using Microsoft.EntityFrameworkCore;
          """),
        S("Declare IndexModel", "Below the usings.",
          "One PageModel reads every department table because they share CompanySuiteDb.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
          namespace CompanySuite.Web.Pages.Dashboard;

          public class IndexModel : PageModel
          {
              private readonly CompanySuiteDbContext _db;
          """),
        S("Add the summary and audit fields", "Inside IndexModel.",
          "Summary carries the six counts; RecentEvents carries the audit trail.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
              public DashboardSummary Summary { get; private set; } = new();
              public List<AuditEvent> RecentEvents { get; private set; } = new();
          """),
        S("Inject the database", "Finish IndexModel's top section.",
          "ASP.NET Core passes the registered DbContext into the constructor.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          "    public IndexModel(CompanySuiteDbContext db) => _db = db;"),
        S("Start OnGetAsync", "Inside IndexModel, replace the constructor line with the constructor and this handler.",
          "CountAsync runs in SQL Server and returns one number per query instead of whole tables.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
              public async Task OnGetAsync()
              {
                  Summary = new DashboardSummary
                  {
                      ActiveEmployees = await _db.Employees.CountAsync(e => e.IsActive),
                      PendingLeave = await _db.LeaveRequests.CountAsync(r => r.Status == "Pending"),
          """),
        S("Count Admin records", "Continue OnGetAsync.",
          "Pending purchases and available assets come from Administration's tables.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
                      PendingPurchases = await _db.PurchaseRequests.CountAsync(r => r.Status == "Pending"),
                      AvailableAssets = await _db.CompanyAssets.CountAsync(a => a.Status == "Available"),
          """),
        S("Count Operations records", "Continue OnGetAsync.",
          "Low stock means 5 or fewer units, so Operations can restock early.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
                      OpenWorkOrders = await _db.WorkOrders.CountAsync(w => w.Status != "Done"),
                      LowStockItems = await _db.InventoryItems.CountAsync(i => i.QuantityOnHand <= 5)
                  };
          """),
        S("Load recent audit events", "Finish OnGetAsync and the class.",
          "The latest 10 changes across all departments appear at the bottom of the dashboard.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.cs", "csharp",
          """
                  RecentEvents = await _db.AuditEvents.OrderByDescending(e => e.ChangedUtc).Take(10).ToListAsync();
              }
          }
          """),
        S("Start the Dashboard Razor page", "NEW FILE: src/CompanySuite.Web/Pages/Dashboard/Index.cshtml.",
          "@page and @model link the view to IndexModel.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml", "razor",
          """
          @page
          @model IndexModel

          <h1>Company Dashboard</h1>
          """, true),
        S("Show HR numbers", "Under the <h1>.",
          "Summary was filled by OnGetAsync from the Employees and LeaveRequests tables.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml", "razor",
          """
          <ul>
              <li>HR · Active employees: @Model.Summary.ActiveEmployees</li>
              <li>HR · Pending leave: @Model.Summary.PendingLeave</li>
          """),
        S("Show Administration numbers", "Continue the list.",
          "These counts read the tables you built in Projects 5 and 6.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml", "razor",
          """
              <li>Admin · Pending purchases: @Model.Summary.PendingPurchases</li>
              <li>Admin · Available assets: @Model.Summary.AvailableAssets</li>
          """),
        S("Show Operations numbers", "Finish the list.",
          "Open work orders and low stock are the two key operations signals.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml", "razor",
          """
              <li>Operations · Open work orders: @Model.Summary.OpenWorkOrders</li>
              <li>Operations · Low stock items: @Model.Summary.LowStockItems</li>
          </ul>
          """),
        S("Show the latest audit events", "At the bottom of Index.cshtml.",
          "The audit list connects the dashboard to the security work from Project 9.",
          "src/CompanySuite.Web/Pages/Dashboard/Index.cshtml", "razor",
          """
          <h2>Latest audit events</h2>
          <ul>
          @foreach (var item in Model.RecentEvents)
          { <li>@item.ChangedUtc — @item.Area #@item.RecordId: @item.Action by @item.ChangedBy</li> }
          </ul>
          """),
        S("Add shared company navigation", "Inside the <nav> element of src/CompanySuite.Web/Pages/Shared/_Layout.cshtml.",
          "One navigation bar connects all the department features into a single real system.",
          "src/CompanySuite.Web/Pages/Shared/_Layout.cshtml", "razor",
          """
          <a asp-page="/Dashboard/Index">Dashboard</a>
          <a asp-page="/Employees/Index">Employees</a>
          <a asp-page="/Leave/Index">Leave</a>
          """),
        S("Add the remaining navigation links", "Inside the same <nav> in _Layout.cshtml.",
          "These links reach Administration, Operations, and Manager Approvals.",
          "src/CompanySuite.Web/Pages/Shared/_Layout.cshtml", "razor",
          """
          <a asp-page="/Assets/Index">Assets</a>
          <a asp-page="/Operations/Index">Operations</a>
          <a asp-page="/Approvals/Index">Approvals</a>
          """),
        S("Run the automatic tests", "Terminal at the solution folder.",
          "dotnet test runs every rule test you added in Projects 2 through 9.",
          "Terminal", "shell",
          "dotnet test"),
        S("Build in Release mode", "Terminal at the solution folder.",
          "A Release build checks compilation with optimizations enabled.",
          "Terminal", "shell",
          "dotnet build -c Release"),
        S("Publish the finished app", "Terminal at the solution folder.",
          "Publish creates the deployable folder with the compiled website and its assets.",
          "Terminal", "shell",
          "dotnet publish src/CompanySuite.Web -c Release -o ./publish")
    };
}
