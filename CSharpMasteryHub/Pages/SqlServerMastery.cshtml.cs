using System.Text.Json;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages;

public class SqlServerMasteryModel : PageModel
{
    public List<SqlModule> Modules { get; } = new()
    {
        new("s1", 1, "What SQL Server Is & How to Use It", "Start here", 12,
            "Understand databases, SQL Server, SSMS, instances, and your first database.",
            new()
            {
                new("s1-c1", "choice",
                    "What is the main job of a database management system like SQL Server?",
                    "", new[]
                    {
                        "To design website logos",
                        "To store, organize, protect, and retrieve data safely",
                        "To compile C# code into an app",
                        "To host email newsletters only"
                    }, 1,
                    "SQL Server stores data in structured tables, keeps it safe, handles many users at once, and lets you query it with T-SQL.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s1-q1", "sql",
                    "Write the T-SQL command to create a new database named TrainingDB.",
                    "-- Type your SQL here\n",
                    Array.Empty<string>(), -1, "",
                    "Use CREATE DATABASE followed by the database name and a semicolon.",
                    "CREATE DATABASE TrainingDB;",
                    new[] { @"\bCREATE\s+DATABASE\b", @"\bTrainingDB\b" },
                    Array.Empty<string>(),
                    "Your statement must create a database called TrainingDB. Example: CREATE DATABASE TrainingDB;")
            }),

        new("s2", 2, "Tables, Data Types & Constraints", "Beginner", 20,
            "Create tables, choose the right data types, and enforce rules with constraints.",
            new()
            {
                new("s2-c1", "choice",
                    "Which constraint guarantees every row has a unique, non-null identifier?",
                    "", new[] { "DEFAULT", "PRIMARY KEY", "CHECK", "NULL" }, 1,
                    "A PRIMARY KEY uniquely identifies each row and automatically rejects NULL values and duplicates.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s2-q1", "sql",
                    "Create a Products table: ProductId (INT, IDENTITY, PRIMARY KEY), Name (NVARCHAR(50) NOT NULL), Price (DECIMAL(10,2) NOT NULL with CHECK Price > 0).",
                    "-- Write CREATE TABLE Products (...)\n",
                    Array.Empty<string>(), -1, "",
                    "Start with CREATE TABLE Products ( ... ); Use IDENTITY(1,1) PRIMARY KEY for ProductId and CHECK (Price > 0) for the price rule.",
                    "CREATE TABLE Products (\n    ProductId INT IDENTITY(1,1) PRIMARY KEY,\n    Name NVARCHAR(50) NOT NULL,\n    Price DECIMAL(10,2) NOT NULL CHECK (Price > 0)\n);",
                    new[]
                    {
                        @"\bCREATE\s+TABLE\s+Products\b",
                        @"\bProductId\b[^\n]*\bINT\b[^\n]*\bPRIMARY\s+KEY\b",
                        @"\bName\b[^,]*\bNVARCHAR\s*\(\s*50\s*\)[^,]*\bNOT\s+NULL\b",
                        @"\bPrice\b[^,]*\bDECIMAL\s*\(\s*10\s*,\s*2\s*\)",
                        @"\bCHECK\s*\(\s*Price\s*>\s*0\s*\)"
                    },
                    Array.Empty<string>(),
                    "Check all four columns: ProductId with INT + PRIMARY KEY, Name NVARCHAR(50) NOT NULL, Price DECIMAL(10,2), and CHECK (Price > 0).")
            }),

        new("s3", 3, "INSERT & SELECT Basics", "Beginner", 18,
            "Add rows safely and read exactly the columns you need.",
            new()
            {
                new("s3-c1", "choice",
                    "Why is listing column names in SELECT better than using SELECT *?",
                    "", new[]
                    {
                        "It makes the query slower",
                        "It returns only needed columns, is clearer, and avoids surprises when the table changes",
                        "It automatically sorts the rows",
                        "It prevents updates to the table"
                    }, 1,
                    "Explicit columns reduce data transfer, document intent, and keep your app from breaking when someone adds a column later.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s3-q1", "sql",
                    "Insert one new user into Users with Name = 'Nora', City = 'Alex', Age = 28, Email = 'nora@example.com'. Always list the columns.",
                    "-- Write INSERT INTO Users (...) VALUES (...)\n",
                    Array.Empty<string>(), -1, "",
                    "Write INSERT INTO Users (Name, City, Age, Email) VALUES ('Nora', 'Alex', 28, 'nora@example.com');",
                    "INSERT INTO Users (Name, City, Age, Email)\nVALUES ('Nora', 'Alex', 28, 'nora@example.com');",
                    new[]
                    {
                        @"\bINSERT\s+INTO\s+Users\b",
                        @"\bVALUES\b",
                        @"'Nora'", @"'Alex'", @"\b28\b", @"'nora@example\.com'"
                    },
                    Array.Empty<string>(),
                    "Your INSERT must name the Users table, list columns, include VALUES, and provide 'Nora', 'Alex', 28, and the email.")
            }),

        new("s4", 4, "Filtering & Sorting", "Beginner", 22,
            "Use WHERE, AND/OR, IN, BETWEEN, LIKE, IS NULL, ORDER BY, and TOP.",
            new()
            {
                new("s4-c1", "choice",
                    "How do you find rows where the Email column has no value?",
                    "", new[] { "WHERE Email = NULL", "WHERE Email == NULL", "WHERE Email IS NULL", "WHERE NULL(Email)" }, 2,
                    "NULL means 'unknown', so it never equals anything. Use IS NULL or IS NOT NULL.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s4-q1", "sql",
                    "Return Name and Age of users in City 'Cairo' who are at least 25 years old, sorted by Age from oldest to youngest.",
                    "-- SELECT Name, Age FROM Users ...\n",
                    Array.Empty<string>(), -1, "",
                    "Combine conditions with AND: WHERE City = 'Cairo' AND Age >= 25, then ORDER BY Age DESC.",
                    "SELECT Name, Age\nFROM Users\nWHERE City = 'Cairo' AND Age >= 25\nORDER BY Age DESC;",
                    new[]
                    {
                        @"\bSELECT\b", @"\bName\b", @"\bAge\b", @"\bFROM\s+Users\b",
                        @"\bWHERE\b", @"City\s*=\s*'Cairo'", @"Age\s*>=\s*25", @"ORDER\s+BY\s+Age\s+DESC\b"
                    },
                    Array.Empty<string>(),
                    "Make sure you filter City = 'Cairo', Age >= 25, and finish with ORDER BY Age DESC.")
            }),

        new("s5", 5, "UPDATE & DELETE — Safely", "Beginner", 18,
            "Change and remove rows without accidents, and always test your WHERE first.",
            new()
            {
                new("s5-c1", "choice",
                    "What happens if you run UPDATE Orders SET Status = 'Shipped' with no WHERE clause?",
                    "", new[]
                    {
                        "Only the first row changes",
                        "Every single row in Orders is updated",
                        "Nothing happens — SQL Server blocks it",
                        "The table is deleted"
                    }, 1,
                    "Without WHERE, UPDATE (and DELETE) affects the entire table. Always check your filter with SELECT first.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s5-q1", "sql",
                    "Update the Orders table: set Status = 'Shipped' only for OrderId = 101.",
                    "-- Write a safe UPDATE statement\n",
                    Array.Empty<string>(), -1, "",
                    "UPDATE Orders SET Status = 'Shipped' WHERE OrderId = 101;",
                    "UPDATE Orders\nSET Status = 'Shipped'\nWHERE OrderId = 101;",
                    new[] { @"\bUPDATE\s+Orders\b", @"\bSET\s+Status\s*=\s*'Shipped'", @"\bWHERE\s+OrderId\s*=\s*101\b" },
                    new[] { @"\bDELETE\b", @"\bDROP\b" },
                    "Use UPDATE Orders, SET Status = 'Shipped', and a WHERE OrderId = 101 filter. Do not use DELETE or DROP.")
            }),

        new("s6", 6, "Functions, CASE & Date Math", "Intermediate", 22,
            "Shape text and dates, handle NULLs, and add calculated columns with CASE.",
            new()
            {
                new("s6-c1", "choice",
                    "Which function returns a fallback value when an expression is NULL?",
                    "", new[] { "ISNULL / COALESCE", "UPPER", "DATEADD", "LEN" }, 0,
                    "ISNULL(value, fallback) and COALESCE(value1, value2, ...) replace NULL with a safe default.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s6-q1", "sql",
                    "Select Name from Users plus a calculated column named AgeGroup: 'Adult' when Age >= 18, otherwise 'Minor'.",
                    "-- Use CASE WHEN ... THEN ... ELSE ... END AS AgeGroup\n",
                    Array.Empty<string>(), -1, "",
                    "SELECT Name, CASE WHEN Age >= 18 THEN 'Adult' ELSE 'Minor' END AS AgeGroup FROM Users;",
                    "SELECT Name,\n       CASE WHEN Age >= 18 THEN 'Adult' ELSE 'Minor' END AS AgeGroup\nFROM Users;",
                    new[]
                    {
                        @"\bSELECT\b", @"\bName\b", @"\bFROM\s+Users\b",
                        @"\bCASE\b", @"\bWHEN\s+Age\s*>=\s*18\b", @"THEN\s*'Adult'", @"ELSE\s*'Minor'", @"\bEND\b", @"AS\s+AgeGroup\b"
                    },
                    Array.Empty<string>(),
                    "Include CASE WHEN Age >= 18 THEN 'Adult' ELSE 'Minor' END AS AgeGroup inside your SELECT.")
            }),

        new("s7", 7, "JOINs — Combine Tables", "Intermediate", 26,
            "Connect related tables with INNER, LEFT, and multi-table JOINs.",
            new()
            {
                new("s7-c1", "choice",
                    "You want every user listed, including users who have no orders. Which JOIN do you use?",
                    "", new[] { "INNER JOIN", "LEFT JOIN from Users", "CROSS JOIN", "RIGHT JOIN from Users" }, 1,
                    "LEFT JOIN keeps every row from the left table (Users) and fills order columns with NULL when there is no match.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s7-q1", "sql",
                    "List each user's Name together with their Order Total using an INNER JOIN between Users and Orders on UserId.",
                    "-- SELECT u.Name, o.Total FROM Users u ...\n",
                    Array.Empty<string>(), -1, "",
                    "Use table aliases: FROM Users u INNER JOIN Orders o ON u.UserId = o.UserId.",
                    "SELECT u.Name, o.Total\nFROM Users u\nINNER JOIN Orders o ON u.UserId = o.UserId;",
                    new[]
                    {
                        @"\bSELECT\b", @"\bFROM\s+Users\b", @"\bJOIN\s+Orders\b",
                        @"\bON\b", @"UserId\s*=\s*", @"\bName\b", @"\bTotal\b"
                    },
                    Array.Empty<string>(),
                    "Join Users and Orders ON their UserId columns and select both Name and Total.")
            }),

        new("s8", 8, "GROUP BY, Aggregates & CTEs", "Intermediate", 25,
            "Summarize data with COUNT, SUM, AVG, GROUP BY, HAVING, and CTEs.",
            new()
            {
                new("s8-c1", "choice",
                    "What is the difference between WHERE and HAVING?",
                    "", new[]
                    {
                        "They are identical",
                        "WHERE filters rows before grouping; HAVING filters groups after GROUP BY",
                        "WHERE only works with JOINs",
                        "HAVING only works with INSERT"
                    }, 1,
                    "WHERE filters individual rows before aggregation. HAVING filters the aggregated groups produced by GROUP BY.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s8-q1", "sql",
                    "Show each user's Name and TotalSpent (SUM of Orders.Total), grouped per user, keeping only users whose total is greater than 100.",
                    "-- SELECT ... GROUP BY ... HAVING ...\n",
                    Array.Empty<string>(), -1, "",
                    "Join Users and Orders, SELECT u.Name, SUM(o.Total) AS TotalSpent, GROUP BY u.Name, HAVING SUM(o.Total) > 100.",
                    "SELECT u.Name, SUM(o.Total) AS TotalSpent\nFROM Users u\nINNER JOIN Orders o ON u.UserId = o.UserId\nGROUP BY u.Name\nHAVING SUM(o.Total) > 100;",
                    new[]
                    {
                        @"\bSELECT\b", @"\bSUM\s*\(\s*o?\.?Total\s*\)", @"\bFROM\s+Users\b", @"\bJOIN\s+Orders\b",
                        @"\bGROUP\s+BY\b", @"\bHAVING\b", @"SUM\s*\(\s*o?\.?Total\s*\)\s*>\s*100"
                    },
                    Array.Empty<string>(),
                    "Use SUM(o.Total), GROUP BY u.Name, and HAVING SUM(o.Total) > 100.")
            }),

        new("s9", 9, "Relationships, Normalization & Integrity", "Intermediate", 24,
            "Design clean tables with foreign keys, junction tables, and 3NF.",
            new()
            {
                new("s9-c1", "choice",
                    "Why do we use a junction table like OrderItems between Orders and Products?",
                    "", new[]
                    {
                        "To make queries slower",
                        "To model a many-to-many relationship cleanly without repeating data",
                        "To delete all orders automatically",
                        "To store passwords"
                    }, 1,
                    "One order can have many products and one product can appear in many orders. A junction table stores each pair with extra data like Quantity.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s9-q1", "sql",
                    "Add a foreign key constraint named FK_Orders_Users on Orders(UserId) referencing Users(UserId).",
                    "-- ALTER TABLE Orders ADD CONSTRAINT ...\n",
                    Array.Empty<string>(), -1, "",
                    "ALTER TABLE Orders ADD CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId);",
                    "ALTER TABLE Orders\nADD CONSTRAINT FK_Orders_Users\nFOREIGN KEY (UserId) REFERENCES Users(UserId);",
                    new[]
                    {
                        @"\bALTER\s+TABLE\s+Orders\b", @"\bFOREIGN\s+KEY\s*\(\s*UserId\s*\)",
                        @"\bREFERENCES\s+Users\s*\(\s*UserId\s*\)"
                    },
                    Array.Empty<string>(),
                    "Use ALTER TABLE Orders with FOREIGN KEY (UserId) REFERENCES Users(UserId).")
            }),

        new("s10", 10, "Indexes & Query Performance", "Advanced", 28,
            "Make queries fast with the right indexes, execution plans, and SARGable filters.",
            new()
            {
                new("s10-c1", "choice",
                    "Which WHERE clause is SARGable (can use an index efficiently)?",
                    "", new[]
                    {
                        "WHERE YEAR(OrderDate) = 2026",
                        "WHERE OrderDate >= '2026-01-01' AND OrderDate < '2027-01-01'",
                        "WHERE LOWER(Name) = 'ada'",
                        "WHERE OrderDate + 1 = '2026-01-02'"
                    }, 1,
                    "Wrapping a column in a function or math forces SQL Server to evaluate every row. Compare the bare column against constants instead.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s10-q1", "sql",
                    "Create a nonclustered index named IX_Orders_OrderDate on Orders(OrderDate) that also INCLUDEs the Total column.",
                    "-- CREATE NONCLUSTERED INDEX ...\n",
                    Array.Empty<string>(), -1, "",
                    "CREATE NONCLUSTERED INDEX IX_Orders_OrderDate ON Orders (OrderDate) INCLUDE (Total);",
                    "CREATE NONCLUSTERED INDEX IX_Orders_OrderDate\nON Orders (OrderDate)\nINCLUDE (Total);",
                    new[]
                    {
                        @"\bCREATE\s+NONCLUSTERED\s+INDEX\b", @"\bIX_Orders_OrderDate\b",
                        @"\bON\s+Orders\b", @"\bOrderDate\b", @"\bINCLUDE\s*\(\s*Total\s*\)"
                    },
                    Array.Empty<string>(),
                    "Create a NONCLUSTERED INDEX on Orders(OrderDate) with INCLUDE (Total).")
            }),

        new("s11", 11, "Transactions, ACID & Locking", "Advanced", 24,
            "Keep data consistent with transactions, error handling, and the right isolation level.",
            new()
            {
                new("s11-c1", "choice",
                    "What does ROLLBACK TRANSACTION do?",
                    "", new[]
                    {
                        "Saves all changes permanently",
                        "Undoes all changes made since BEGIN TRANSACTION",
                        "Deletes the whole database",
                        "Creates a backup file"
                    }, 1,
                    "ROLLBACK reverses every change inside the current transaction, returning the data to how it was before BEGIN TRANSACTION.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s11-q1", "sql",
                    "Write a transaction that inserts a row into Orders (UserId, OrderDate, Total, Status) and then commits it.",
                    "-- BEGIN TRANSACTION; INSERT ...; COMMIT TRANSACTION;\n",
                    Array.Empty<string>(), -1, "",
                    "Start with BEGIN TRANSACTION (or BEGIN TRAN), INSERT INTO Orders (...) VALUES (...), then COMMIT TRANSACTION (or COMMIT).",
                    "BEGIN TRANSACTION;\nINSERT INTO Orders (UserId, OrderDate, Total, Status)\nVALUES (1, '2026-01-15', 49.99, 'New');\nCOMMIT TRANSACTION;",
                    new[]
                    {
                        @"\bBEGIN\s+TRAN", @"\bINSERT\s+INTO\s+Orders\b", @"\bVALUES\b", @"\bCOMMIT\b"
                    },
                    Array.Empty<string>(),
                    "Your script needs BEGIN TRANSACTION, INSERT INTO Orders with VALUES, and COMMIT.")
            }),

        new("s12", 12, "Security, Backup & Real-World Management", "Master", 30,
            "Protect the server, back up and restore databases, automate jobs, and monitor health.",
            new()
            {
                new("s12-c1", "choice",
                    "Which backup contains only the changes made since the last FULL backup?",
                    "", new[] { "Differential backup", "Transaction log backup", "Copy-only full backup", "Tail-log only" }, 0,
                    "A differential backup captures everything changed since the last full backup, so restores need the full backup plus the latest differential.",
                    "", "", Array.Empty<string>(), Array.Empty<string>(), ""),
                new("s12-q1", "sql",
                    "Write a full backup command for TrainingDB to disk at 'C:\\Backups\\TrainingDB.bak'.",
                    "-- BACKUP DATABASE ... TO DISK = ...\n",
                    Array.Empty<string>(), -1, "",
                    "BACKUP DATABASE TrainingDB TO DISK = 'C:\\Backups\\TrainingDB.bak';",
                    "BACKUP DATABASE TrainingDB\nTO DISK = 'C:\\Backups\\TrainingDB.bak';",
                    new[] { @"\bBACKUP\s+DATABASE\s+TrainingDB\b", @"\bTO\s+DISK\s*=", @"\.bak" },
                    Array.Empty<string>(),
                    "Use BACKUP DATABASE TrainingDB TO DISK = 'C:\\Backups\\TrainingDB.bak';")
            })
    };

    public Dictionary<string, string> Snippets { get; } = new(StringComparer.Ordinal)
    {
        ["s1-connect"] = """
            -- Connect in SQL Server Management Studio (SSMS):
            -- Server name: localhost  (or .\SQLEXPRESS for Express edition)
            -- Authentication: Windows Authentication (easiest locally)
            -- Then: File > New > Query, pick TrainingDB, and run your T-SQL.

            SELECT @@VERSION;          -- shows your SQL Server version
            SELECT DB_NAME();          -- current database
            """,

        ["s1-createdb"] = """
            CREATE DATABASE TrainingDB;
            GO

            USE TrainingDB;
            GO

            -- Always know which database your query is running against!
            SELECT name FROM sys.databases ORDER BY name;
            """,

        ["s2-users"] = """
            CREATE TABLE Users (
                UserId   INT IDENTITY(1,1) PRIMARY KEY,   -- auto-numbered unique id
                Name     NVARCHAR(50) NOT NULL,           -- required text (Unicode)
                City     NVARCHAR(50) NULL,
                Age      INT NOT NULL CHECK (Age >= 0),
                Email    NVARCHAR(100) NOT NULL UNIQUE,
                CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
            );
            """,

        ["s2-orders"] = """
            CREATE TABLE Orders (
                OrderId   INT IDENTITY(1,1) PRIMARY KEY,
                UserId    INT NOT NULL,                   -- points to Users(UserId)
                OrderDate DATE NOT NULL DEFAULT GETDATE(),
                Total     DECIMAL(10,2) NOT NULL CHECK (Total >= 0),
                Status    NVARCHAR(20) NOT NULL DEFAULT 'New',

                CONSTRAINT FK_Orders_Users
                    FOREIGN KEY (UserId) REFERENCES Users(UserId)
            );
            """,

        ["s3-insert"] = """
            -- Always name the columns, in the same order as the values
            INSERT INTO Users (Name, City, Age, Email)
            VALUES ('Ada', 'Cairo', 30, 'ada@example.com');

            -- Insert several rows in one statement
            INSERT INTO Users (Name, City, Age, Email) VALUES
                ('Grace', 'Alex', 27, 'grace@example.com'),
                ('Alan',  'Giza', 41, 'alan@example.com');
            """,

        ["s3-select"] = """
            -- Prefer explicit columns over SELECT *
            SELECT UserId, Name, City FROM Users;

            -- Aliases make output readable
            SELECT Name AS CustomerName, City AS HomeCity FROM Users;

            -- DISTINCT removes duplicate values
            SELECT DISTINCT City FROM Users;
            """,

        ["s4-where"] = """
            SELECT Name, City, Age
            FROM Users
            WHERE City = 'Cairo'
              AND Age >= 25
              AND Email IS NOT NULL;

            -- Other useful filters
            -- WHERE City IN ('Cairo', 'Alex')
            -- WHERE Age BETWEEN 20 AND 40
            -- WHERE Name LIKE 'A%'      (starts with A)
            -- WHERE Name LIKE '%ada%'   (contains ada)
            """,

        ["s4-sort"] = """
            SELECT TOP (5) Name, Age
            FROM Users
            ORDER BY Age DESC, Name ASC;

            -- Paging (SQL Server 2012+)
            SELECT Name, Age
            FROM Users
            ORDER BY Age DESC
            OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;
            """,

        ["s5-update"] = """
            -- STEP 1: preview the exact rows with the same WHERE
            SELECT OrderId, Status FROM Orders WHERE OrderId = 101;

            -- STEP 2: update only those rows
            UPDATE Orders
            SET Status = 'Shipped'
            WHERE OrderId = 101;

            SELECT @@ROWCOUNT AS RowsChanged;   -- always check how many rows changed
            """,

        ["s5-delete"] = """
            -- DELETE removes rows (can be rolled back inside a transaction)
            DELETE FROM Orders
            WHERE OrderId = 101;

            -- TRUNCATE removes EVERY row, resets IDENTITY, and is not row-logged
            -- Use TRUNCATE only on scratch/temp tables, never with a WHERE clause.
            -- TRUNCATE TABLE Orders;
            """,

        ["s6-func"] = """
            SELECT
                UPPER(Name)          AS UpperName,
                LEN(Name)            AS NameLength,
                TRIM(Name)           AS CleanName,
                Age + 5              AS AgeInFiveYears,
                ISNULL(City, 'Unknown') AS SafeCity
            FROM Users;

            SELECT
                GETDATE()                         AS NowLocal,
                DATEADD(DAY, 7, OrderDate)        AS WeekLater,
                DATEDIFF(DAY, OrderDate, GETDATE()) AS DaysSinceOrder
            FROM Orders;
            """,

        ["s6-case"] = """
            SELECT
                Name,
                CASE
                    WHEN Age < 18 THEN 'Minor'
                    WHEN Age < 60 THEN 'Adult'
                    ELSE 'Senior'
                END AS AgeGroup
            FROM Users;

            -- CAST / CONVERT for explicit type changes
            SELECT CAST(Total AS INT) AS WholeTotal FROM Orders;
            """,

        ["s7-inner"] = """
            -- INNER JOIN: only rows that match in BOTH tables
            SELECT u.Name, o.OrderId, o.Total, o.OrderDate
            FROM Users u
            INNER JOIN Orders o ON u.UserId = o.UserId
            ORDER BY o.OrderDate DESC;
            """,

        ["s7-left"] = """
            -- LEFT JOIN: all users, whether or not they have orders
            SELECT u.Name, o.OrderId, o.Total
            FROM Users u
            LEFT JOIN Orders o ON u.UserId = o.UserId;

            -- Three tables at once (junction table)
            SELECT u.Name, p.Name AS Product, oi.Quantity
            FROM Orders o
            JOIN Users u        ON o.UserId = u.UserId
            JOIN OrderItems oi  ON o.OrderId = oi.OrderId
            JOIN Products p     ON oi.ProductId = p.ProductId;
            """,

        ["s8-group"] = """
            -- Aggregate per group, then filter groups with HAVING
            SELECT u.City, COUNT(o.OrderId) AS OrderCount, SUM(o.Total) AS Revenue
            FROM Users u
            JOIN Orders o ON u.UserId = o.UserId
            WHERE o.Status <> 'Cancelled'       -- filters rows BEFORE grouping
            GROUP BY u.City
            HAVING SUM(o.Total) > 100           -- filters groups AFTER grouping
            ORDER BY Revenue DESC;
            """,

        ["s8-cte"] = """
            -- CTE (Common Table Expression): a named temporary result set
            WITH BigOrders AS (
                SELECT UserId, SUM(Total) AS TotalSpent
                FROM Orders
                GROUP BY UserId
            )
            SELECT u.Name, b.TotalSpent
            FROM BigOrders b
            JOIN Users u ON u.UserId = b.UserId
            WHERE b.TotalSpent > 500;
            """,

        ["s9-fk"] = """
            CREATE TABLE OrderItems (
                OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
                OrderId     INT NOT NULL,
                ProductId   INT NOT NULL,
                Quantity    INT NOT NULL CHECK (Quantity > 0),

                CONSTRAINT FK_OrderItems_Orders
                    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
                CONSTRAINT FK_OrderItems_Products
                    FOREIGN KEY (ProductId) REFERENCES Products(ProductId),

                CONSTRAINT UQ_Order_Product UNIQUE (OrderId, ProductId)
            );
            """,

        ["s9-junction"] = """
            -- Normalization in one minute:
            -- 1NF: one value per cell, no repeating columns (no Phone1, Phone2, Phone3)
            -- 2NF: every non-key column depends on the WHOLE primary key
            -- 3NF: no non-key column depends on another non-key column
            --       (store City once in Users, not repeated in every Order row)
            """,

        ["s10-index"] = """
            -- Clustered index: the table's physical order (one per table, often the PK)
            -- Nonclustered index: a separate lookup structure pointing back to rows

            CREATE NONCLUSTERED INDEX IX_Orders_OrderDate
                ON Orders (OrderDate)
                INCLUDE (Total, Status);   -- covering index for common queries

            -- Remove an index that costs more than it helps
            -- DROP INDEX IX_Orders_OrderDate ON Orders;
            """,

        ["s10-stats"] = """
            SET STATISTICS IO ON;
            SET STATISTICS TIME ON;

            SELECT OrderId, Total
            FROM Orders
            WHERE OrderDate >= '2026-01-01';

            -- Look for: logical reads (lower is better), CPU time, elapsed time.
            -- Press Ctrl+M in SSMS to see the graphical execution plan.
            -- Watch for table/index SCANs on big tables and key lookup warnings.
            """,

        ["s11-tran"] = """
            BEGIN TRANSACTION;

            UPDATE Accounts SET Balance = Balance - 100 WHERE AccountId = 1;
            UPDATE Accounts SET Balance = Balance + 100 WHERE AccountId = 2;

            -- If anything looks wrong: ROLLBACK TRANSACTION;
            COMMIT TRANSACTION;
            """,

        ["s11-trycatch"] = """
            SET XACT_ABORT ON;   -- automatically roll back on most runtime errors

            BEGIN TRY
                BEGIN TRANSACTION;
                INSERT INTO Orders (UserId, OrderDate, Total, Status)
                VALUES (1, GETDATE(), 49.99, 'New');
                COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                SELECT ERROR_MESSAGE() AS ErrorMessage;
                THROW;           -- re-raise so the app knows it failed
            END CATCH;
            """,

        ["s12-security"] = """
            -- Create a server login, then a database user, then grant least privilege
            CREATE LOGIN AppReader WITH PASSWORD = 'UseAStrongSecret!2026';
            USE TrainingDB;
            CREATE USER AppReader FOR LOGIN AppReader;
            ALTER ROLE db_datareader ADD MEMBER AppReader;   -- SELECT only

            -- Never give apps db_owner or sysadmin.
            -- Prefer Windows/Entra authentication and managed identities in production.
            """,

        ["s12-backup"] = """
            -- Simple recovery model: FULL backups (plus DIFFERENTIAL if data is large)
            BACKUP DATABASE TrainingDB
                TO DISK = 'C:\Backups\TrainingDB.bak'
                WITH COMPRESSION, INIT;

            -- Full recovery model: add transaction log backups every 5–15 minutes
            BACKUP LOG TrainingDB
                TO DISK = 'C:\Backups\TrainingDB_Log.trn'
                WITH COMPRESSION;

            -- Restore test (always test restores!)
            -- RESTORE DATABASE TrainingDB_Restore
            --   FROM DISK = 'C:\Backups\TrainingDB.bak'
            --   WITH MOVE 'TrainingDB' TO 'C:\Data\TrainingDB_Restore.mdf',
            --        MOVE 'TrainingDB_log' TO 'C:\Data\TrainingDB_Restore.ldf';
            """,

        ["s12-check"] = """
            DBCC CHECKDB ('TrainingDB') WITH NO_INFOMSGS;  -- checks data integrity

            -- What is happening right now?
            SELECT * FROM sys.dm_exec_requests WHERE session_id > 50;
            SELECT name, state_desc, recovery_model_desc FROM sys.databases;
            """
    };

    public string RulesJson =>
        JsonSerializer.Serialize(
            Modules.SelectMany(m => m.Tasks).ToDictionary(t => t.Id, t => new
            {
                type = t.Type,
                correctIndex = t.CorrectIndex,
                explanation = t.Explanation,
                hint = t.Hint,
                solution = t.Solution,
                must = t.Must,
                forbid = t.Forbid,
                feedback = t.Feedback
            }),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    public void OnGet() { }
}

public record SqlModule(string Id, int Number, string Title, string Level, int Minutes, string Summary, List<SqlTask> Tasks);

public record SqlTask(
    string Id,
    string Type,
    string Prompt,
    string Starter,
    string[] Options,
    int CorrectIndex,
    string Explanation,
    string Hint,
    string Solution,
    string[] Must,
    string[] Forbid,
    string Feedback);
