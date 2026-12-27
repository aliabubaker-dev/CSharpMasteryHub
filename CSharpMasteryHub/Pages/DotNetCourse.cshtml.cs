using CSharpMasteryHub.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpMasteryHub.Pages;

public class DotNetCourseModel : PageModel
{
    public List<CourseModule> Modules { get; } = BuildModules()
        .Select(module => module with { Test = BuildLessonTest(module.Id) })
        .ToList();
    public List<CourseQuizQuestion> QuizQuestions { get; } = BuildQuiz();
    public List<GlossaryTerm> Glossary { get; } = BuildGlossary();

    public string Highlight(string code, string language = "csharp")
        => CSharpHighlighter.Render(code, language);

    public string Inline(string text)
        => CSharpHighlighter.Inline(text);

    private static List<CourseModule> BuildModules() => new()
    {
        new("m1", 1, "Start here", "Brand new to coding", 10, "Welcome — start from zero",
            "No coding experience? That is completely fine. Learn what coding is and get Visual Studio ready before writing your first line.", "fa-seedling",
            new()
            {
                LessonSection.Text("What is coding?", "Coding is writing clear instructions for a computer. Think of a recipe: the computer follows each step in order. It does not expect you to know anything already, and it will not guess what you meant."),
                LessonSection.Table("Four words to know", new[] { "Word", "Simple meaning" },
                    new[] { "Code", "Instructions written for a computer." },
                    new[] { "C#", "The language we will use to write instructions. Say 'C sharp'." },
                    new[] { ".NET", "A free Microsoft platform that helps C# programs run." },
                    new[] { "Visual Studio", "An app where you write colorful code and run it with a button." }),
                LessonSection.Steps("Get ready in Visual Studio", "Download **Visual Studio Community** from `visualstudio.microsoft.com`.", "In the installer, select **.NET desktop development**.", "Open Visual Studio and choose **Create a new project**. You do not need to create anything yet."),
                LessonSection.Callout("plain", "You do not need to memorize anything", "Take your time. Every new word will be explained before you need it. Getting an error is a normal part of learning, not a sign that you cannot code."),
                LessonSection.TryIt("Get comfortable with the screen", "Open Visual Studio and find the **Create a new project** button. That is all for this lesson. Next, we will make your first tiny program.")
            }),
        new("m2", 2, "First steps", "Beginner", 10, "Write your first C# program",
            "Create a small app that says hello. Learn how to run it and what each part of the code means.", "fa-terminal",
            new()
            {
                LessonSection.Steps("Create a Console App", "Choose **Create a new project**.", "Pick **Console App** with **C#** and click **Next**.", "Name it `MyFirstApp`, choose a folder, then click **Create**.", "Open `Program.cs`. Replace its contents with the example below, then press the green **Start** button."),
                LessonSection.Code("Your first code", "Program.cs", "csharp", "// Show a message in the console window\nConsole.WriteLine(\"Hello! I am learning C#.\");\n\nConsole.WriteLine(\"I wrote my first program!\");", "You should see both messages in the window that opens."),
                LessonSection.Table("What the code says", new[] { "Code part", "Plain-English meaning" },
                    new[] { "`Console`", "The text window for your program." },
                    new[] { "`WriteLine`", "Show a line of text, then move to the next line." },
                    new[] { "Text inside `\" \"`", "The exact words you want to show." },
                    new[] { "`;`", "Marks the end of this instruction." },
                    new[] { "`//`", "Starts a note for people. The computer ignores it." }),
                LessonSection.TryIt("Change the message", "Change the words inside the quotes to say your name.", "Add another `Console.WriteLine` line.", "Press the green **Start** button again and see what changed.")
            }),
        new("m3", 3, "First steps", "Beginner", 12, "Save information with variables",
            "Give information a name so your program can remember and use it.", "fa-box",
            new()
            {
                LessonSection.Text("A variable is a labeled box", "A **variable** is a named place to keep information while your program is running. For example, a box named `name` can hold text, and a box named `age` can hold a whole number."),
                LessonSection.Code("Keep and show information", "Program.cs", "csharp", "string name = \"Sam\";\nint age = 20;\nbool likesCoding = true;\n\nConsole.WriteLine($\"Hi, {name}!\");\nConsole.WriteLine($\"You are {age} years old.\");\nConsole.WriteLine($\"Likes coding: {likesCoding}\");", "`string` holds text, `int` holds a whole number, and `bool` holds true or false."),
                LessonSection.Callout("tip", "The dollar sign in `$\"...\"`", "The `$` lets you place a variable inside a sentence using `{ }`. For example, `$\"Hi, {name}!\"` shows `Hi, Sam!` when `name` is `Sam`."),
                LessonSection.TryIt("Make a mini profile", "Create variables for your name, favorite food, and age.", "Print one friendly sentence that uses all three variables.", "Change one value and run the program again.")
            }),
        new("m4", 4, "First steps", "Beginner", 12, "Ask questions and do simple math",
            "Let someone type an answer, then use that answer in your program.", "fa-calculator",
            new()
            {
                LessonSection.Text("Your program can listen, too", "`Console.WriteLine` shows a message. `Console.ReadLine` waits for someone to type a reply. What they type starts as text, so we use `int.TryParse` when we want a whole number."),
                LessonSection.Code("Ask for a name and age", "Program.cs", "csharp", "Console.Write(\"What is your name? \");\nstring name = Console.ReadLine() ?? \"friend\";\n\nConsole.Write(\"How old are you? \");\nbool isNumber = int.TryParse(Console.ReadLine(), out int age);\n\nif (isNumber)\n{\n    Console.WriteLine($\"Hi {name}! Next year you will be {age + 1}.\");\n}\nelse\n{\n    Console.WriteLine(\"Please enter your age as a number.\");\n}", "`TryParse` checks if the answer is a number. It avoids crashing when someone types something unexpected."),
                LessonSection.TryIt("Make a simple calculator", "Ask for two numbers.", "Add them together and show the answer.", "Try typing a word instead of a number. Your program should respond politely.")
            }),
        new("m5", 5, "First steps", "Beginner", 12, "Make choices with if and else",
            "Teach your program to choose what to do based on an answer.", "fa-code-branch",
            new()
            {
                LessonSection.Text("A program can check a condition", "An `if` statement asks a question with a true-or-false answer. If the answer is true, the code inside its braces `{ }` runs. `else` gives the program another choice when the answer is false."),
                LessonSection.Code("Choose a message", "Program.cs", "csharp", "int score = 75;\n\nif (score >= 90)\n{\n    Console.WriteLine(\"Great job!\");\n}\nelse if (score >= 60)\n{\n    Console.WriteLine(\"You passed.\");\n}\nelse\n{\n    Console.WriteLine(\"Keep practicing.\");\n}", "Try changing `score` to 95, 70, and 40. Run the program each time."),
                LessonSection.Table("Useful comparison signs", new[] { "Sign", "Meaning" },
                    new[] { "`==`", "is the same as" }, new[] { "`!=`", "is not the same as" }, new[] { "`>`", "is greater than" }, new[] { "`<`", "is less than" }, new[] { "`>=`", "is greater than or equal to" }),
                LessonSection.TryIt("Even or odd?", "Make an `int number` variable.", "Use `number % 2 == 0` to check if it is even. `%` gives the leftover amount after dividing.", "Show `Even` or `Odd` depending on the answer.")
            }),
        new("m6", 6, "First steps", "Beginner", 12, "Repeat work with loops",
            "Use a loop to repeat instructions instead of copying the same line many times.", "fa-rotate",
            new()
            {
                LessonSection.Text("A loop repeats instructions", "If you want to print numbers from 1 to 5, you could write five print lines. A **loop** is a shorter way: write the instruction once and let C# repeat it."),
                LessonSection.Code("Count to five", "Program.cs", "csharp", "for (int number = 1; number <= 5; number++)\n{\n    Console.WriteLine(number);\n}", "Start at 1, keep going while the number is 5 or less, then add 1 each time."),
                LessonSection.Callout("note", "Meet `foreach`", "When you have a group of things, `foreach` visits each one for you. We will use it with lists in the next lessons."),
                LessonSection.TryIt("Print a times table", "Use a `for` loop to print the 5 times table from 1 to 10.", "Change it to print the 7 times table.", "If it never stops, click the red **Stop** button in Visual Studio.")
            }),
        new("m7", 7, "Build useful skills", "Beginner", 12, "Group instructions into methods",
            "Give a set of instructions a name so you can use it again.", "fa-cubes-stacked",
            new()
            {
                LessonSection.Text("A method is a named job", "A **method** is a small group of instructions with a name. You can run it whenever you need that job done. Some methods can also give an answer back."),
                LessonSection.Code("Make and use a method", "Program.cs", "csharp", "Console.WriteLine(Add(3, 4));\n\nstatic int Add(int firstNumber, int secondNumber)\n{\n    return firstNumber + secondNumber;\n}", "`Add(3, 4)` runs the method. `return` sends the answer back, so the program prints 7."),
                LessonSection.TryIt("Write a greeting method", "Create a method called `SayHello` that receives a name.", "Make it print a greeting using that name.", "Call it with two different names.")
            }),
        new("m8", 8, "Build useful skills", "Beginner", 14, "Keep many things in a list",
            "Store a group of values together and work through them one at a time.", "fa-list-check",
            new()
            {
                LessonSection.Text("A list is like a shopping list", "A `List<string>` keeps many pieces of text together. You can add items, count them, and visit them one by one. The list grows when you add more."),
                LessonSection.Code("Make a short task list", "Program.cs", "csharp", "List<string> tasks = new List<string>();\n\ntasks.Add(\"Learn C#\");\ntasks.Add(\"Take a break\");\ntasks.Add(\"Practice again\");\n\nforeach (string task in tasks)\n{\n    Console.WriteLine(task);\n}\n\nConsole.WriteLine($\"You have {tasks.Count} tasks.\");", "In Visual Studio, if `List` is not recognized, add `using System.Collections.Generic;` at the top. New project templates often add common imports for you."),
                LessonSection.TryIt("Make your own list", "Create a list of three favorite movies, foods, or hobbies.", "Print each item using `foreach`.", "Add one more item and run it again.")
            }),
        new("m9", 9, "Build useful skills", "Beginner to intermediate", 14, "Create your own kind of thing",
            "Use a class as a blueprint and create objects from it.", "fa-shapes",
            new()
            {
                LessonSection.Text("Classes and objects", "A **class** is a blueprint. An **object** is one thing made from that blueprint. For example, `Pet` can be a blueprint, while `myPet` is one pet with its own name."),
                LessonSection.Code("Create a Pet", "Program.cs", "csharp", "Pet myPet = new Pet();\nmyPet.Name = \"Milo\";\nConsole.WriteLine($\"My pet is {myPet.Name}.\");\n\nclass Pet\n{\n    public string Name { get; set; } = \"\";\n}", "The class goes after the everyday instructions in this simple console app."),
                LessonSection.Callout("plain", "Do not worry about every symbol", "For now, remember just this: a class describes a kind of thing, and `new Pet()` makes one. You will understand more as you practice."),
                LessonSection.TryIt("Describe a book", "Create a `Book` class with a `Title` and an `Author`.", "Make two book objects and print their titles.")
            }),
        new("m10", 10, "Build useful skills", "Intermediate", 14, "Save information and handle mistakes",
            "Keep simple data in a file, and give helpful messages when something goes wrong.", "fa-floppy-disk",
            new()
            {
                LessonSection.Text("Variables disappear when an app closes", "A variable only lasts while your program is running. A file can keep simple information so you can read it next time. JSON is a common text format for saving data."),
                LessonSection.Code("Save and read a file", "Program.cs", "csharp", "string fileName = \"message.txt\";\nFile.WriteAllText(fileName, \"Hello again!\");\n\nstring savedMessage = File.ReadAllText(fileName);\nConsole.WriteLine(savedMessage);", "This creates a small file next to your program and prints the saved message."),
                LessonSection.Callout("tip", "Errors are part of coding", "If your code has a red underline, pause and read the message. Check the line number and look for a missing quote, bracket, or semicolon. Fixing errors is a normal coding skill."),
                LessonSection.TryIt("Remember a favorite", "Ask the user for their favorite food.", "Save it to a text file.", "Run the app again and read the saved answer.")
            }),
        new("m11", 11, "Build real apps", "Intermediate", 16, "Debug and test your work",
            "Use Visual Studio tools to find problems and check that your code gives the expected answer.", "fa-bug",
            new()
            {
                LessonSection.Text("Debugging means investigating", "A **bug** is a mistake in a program. Visual Studio's debugger lets you pause your program and look at what is happening instead of guessing."),
                LessonSection.Steps("Try a breakpoint", "Click in the left margin beside a line of code. A red dot appears; it is called a **breakpoint**.", "Press **F5** to run. The program pauses when it reaches the red dot.", "Hover over a variable to see its current value. Press **F10** to move to the next line.", "Press **Shift + F5** to stop debugging."),
                LessonSection.Code("A tiny method to test", "Program.cs", "csharp", "static bool IsEven(int number)\n{\n    return number % 2 == 0;\n}\n\nConsole.WriteLine(IsEven(4)); // True\nConsole.WriteLine(IsEven(7)); // False", "A test checks if code behaves the way you expect. Later, you can have tests run automatically."),
                LessonSection.TryIt("Find a bug on purpose", "Set `int answer = 2 + 2;` and place a breakpoint on that line.", "Run with F5 and inspect `answer`.", "Change the code, run again, and compare the value.")
            }),
        new("m12", 12, "Build real apps", "Intermediate", 18, "Build your first web page",
            "Use ASP.NET Core to make a page that opens in a browser.", "fa-globe",
            new()
            {
                LessonSection.Text("A website is a page sent to a browser", "Your browser asks a web app for a page. ASP.NET Core is a set of .NET tools for building websites. Start with one page and simple HTML; we will add more later."),
                LessonSection.Steps("Create the web app", "In Visual Studio choose **Create a new project**.", "Choose **ASP.NET Core Web App (Razor Pages)**.", "Name the project `MyFirstWebsite` and click **Create**.", "Press the green **Start** button. Your browser opens your new website."),
                LessonSection.Code("Change the home page", "Pages/Index.cshtml", "html", "@page\n@model IndexModel\n\n<h1>Hello from my website!</h1>\n<p>I made this page with ASP.NET Core.</p>", "Change the words between the tags, save, and refresh the browser."),
                LessonSection.Callout("note", "Three simple pieces", "HTML describes what is on the page. CSS makes it look nice. C# can add information and make choices. This course will introduce them one step at a time."),
                LessonSection.TryIt("Personalize your page", "Put your name in the heading.", "Add a paragraph about something you like.", "Save and refresh your browser.")
            }),
        new("m13", 13, "Build real apps", "Intermediate to advanced", 20, "Let apps share data with an API",
            "Learn how a simple API sends information to another app.", "fa-plug",
            new()
            {
                LessonSection.Text("An API lets apps talk", "An API is a set of addresses an app can ask for data. For example, a weather app can ask a weather API for today's forecast. A common format for this data is JSON."),
                LessonSection.Code("A tiny web API", "Program.cs", "csharp", "var builder = WebApplication.CreateBuilder(args);\nvar app = builder.Build();\n\napp.MapGet(\"/hello\", () => \"Hello from my API!\");\napp.MapGet(\"/colors\", () => new[] { \"blue\", \"green\", \"purple\" });\n\napp.Run();", "Run the project and open `/hello` or `/colors` in your browser. The app keeps this example simple; a real API needs more setup and safety checks."),
                LessonSection.Table("Two words you will see", new[] { "Word", "Simple meaning" }, new[] { "GET", "Ask the app to send something back." }, new[] { "JSON", "A text format apps use to share data." }),
                LessonSection.TryIt("Add one more address", "Add an address called `/message`.", "Make it return a short message.", "Run the app and visit `/message` in your browser.")
            }),
        new("m14", 14, "Keep going", "Advanced next steps", 18, "Where to go after the basics",
            "Put your skills together, then choose the next topic at a comfortable pace.", "fa-rocket",
            new()
            {
                LessonSection.Text("You have learned the building blocks", "You started with simple instructions, then used variables, choices, loops, methods, lists, and classes. You also made a web page. That is a strong start. You are not expected to know everything yet."),
                LessonSection.Table("A good next order", new[] { "Step", "What to learn next" },
                    new[] { "1", "Build a small console to-do list and let it save tasks." },
                    new[] { "2", "Learn how a database stores information after an app closes." },
                    new[] { "3", "Add a database to a website using Entity Framework Core." },
                    new[] { "4", "Learn login, automated tests, and how to publish a website." },
                    new[] { "5", "Explore advanced topics such as async code and app architecture." }),
                LessonSection.Callout("tip", "Small finished projects beat big unfinished ones", "Build one tiny project that works. Then add one feature. Search for new words when you meet them, and use the Visual Studio debugger when something surprises you."),
                LessonSection.TryIt("Choose your first project", "Pick one idea: a to-do list, a quiz, or a favorite-books list.", "Write down what it should do in three short sentences.", "Build one small part, run it, and celebrate that progress.")
            })
    };

    private static List<CourseQuizQuestion> BuildLessonTest(string lessonId) => lessonId switch
    {
        "m1" => new()
        {
            new("What does coding mean?", new[] { "Giving a computer instructions", "Building a computer", "Browsing the internet", "Drawing a picture" }, 0, "Code is a set of instructions for a computer."),
            new("Which language are you learning in this course?", new[] { "HTML", "C#", "SQL", "Java" }, 1, "This course teaches C#, pronounced C sharp."),
            new("What is Visual Studio for?", new[] { "Writing and running code", "Replacing the computer", "Creating internet access", "Storing all websites" }, 0, "Visual Studio is an app for writing, running, and checking code.")
        },
        "m2" => new()
        {
            new("What does `Console.WriteLine` do?", new[] { "Shows a line of text", "Asks for a password", "Creates a new file", "Stops the computer" }, 0, "WriteLine shows text in the console window."),
            new("Why is text placed between quotation marks?", new[] { "To show C# that it is plain text", "To make it a comment", "To make the app faster", "To save it to a file" }, 0, "Quotation marks tell C# to treat the words as text."),
            new("What does a semicolon do at the end of many C# instructions?", new[] { "Ends the instruction", "Starts a new project", "Shows a message", "Repeats the line" }, 0, "A semicolon marks the end of many C# instructions.")
        },
        "m3" => new()
        {
            new("What is a variable?", new[] { "A named place to keep information", "A button in Visual Studio", "A kind of website", "A computer error" }, 0, "A variable is a named place that holds a value while the app runs."),
            new("Which type is used for text?", new[] { "int", "bool", "string", "double" }, 2, "A string stores text such as a name or a sentence."),
            new("What does `$\"Hi, {name}!\"` let you do?", new[] { "Put the value of name inside the sentence", "Delete the name", "Create a loop", "Save the sentence to a file" }, 0, "The dollar sign allows a variable value inside the sentence's braces.")
        },
        "m4" => new()
        {
            new("What does `Console.ReadLine()` give back?", new[] { "What the user typed as text", "A whole number every time", "A new window", "A saved file" }, 0, "ReadLine returns the user's answer as text."),
            new("Why use `int.TryParse`?", new[] { "To check whether text can be read as a whole number", "To print a message", "To repeat a line", "To create a class" }, 0, "TryParse checks if the input can be converted without crashing the app."),
            new("What does `age + 1` do when age is a number?", new[] { "Adds one to age", "Changes age into text", "Checks if age is a name", "Stops the program" }, 0, "The plus sign adds numbers together.")
        },
        "m5" => new()
        {
            new("When does the code inside `if` run?", new[] { "When its check is true", "Every time no matter what", "Only when the app closes", "When Visual Studio opens" }, 0, "The if block runs when its condition is true."),
            new("What does `else` mean?", new[] { "Do this when the `if` check was false", "Repeat the previous line", "Save a value", "Make a new variable" }, 0, "Else provides another path when the if condition is false."),
            new("Which sign asks whether two values are equal?", new[] { "=", "==", "=>", "++" }, 1, "Two equal signs compare values. One equal sign assigns a value.")
        },
        "m6" => new()
        {
            new("What is a loop for?", new[] { "Repeating instructions", "Saving a password", "Making a website colorful", "Closing Visual Studio" }, 0, "A loop repeats a set of instructions."),
            new("What happens to `number++`?", new[] { "It adds one to number", "It subtracts one", "It clears number", "It prints number" }, 0, "The ++ operator adds one to the value."),
            new("What should you make sure about a loop?", new[] { "It has a way to stop", "It has no instructions", "It only uses text", "It starts Visual Studio" }, 0, "A loop needs a condition that eventually becomes false, or another clear way to stop.")
        },
        "m7" => new()
        {
            new("What is a method?", new[] { "A named group of instructions you can reuse", "A screen color", "A saved file", "A kind of number" }, 0, "A method gives a reusable job a name."),
            new("What are the values given to a method called?", new[] { "Parameters", "Windows", "Folders", "Comments" }, 0, "Parameters are the inputs a method receives."),
            new("What does `return` do in the Add example?", new[] { "Sends the answer back", "Repeats the method forever", "Deletes both numbers", "Shows Visual Studio" }, 0, "Return sends the method's result back to the code that called it.")
        },
        "m8" => new()
        {
            new("What is a `List<string>` useful for?", new[] { "Keeping many pieces of text together", "Making one number", "Creating a website", "Finding syntax colors" }, 0, "A list stores a group of values, and string means those values are text."),
            new("What does `tasks.Add(...)` do?", new[] { "Adds an item to the list", "Removes every item", "Counts the items", "Closes the program" }, 0, "Add puts a new item at the end of the list."),
            new("What does `foreach` do with a list?", new[] { "Visits each item one at a time", "Deletes the list", "Changes every item to a number", "Opens a browser" }, 0, "Foreach runs its instructions once for each item in the collection.")
        },
        "m9" => new()
        {
            new("What is a class?", new[] { "A blueprint for a kind of thing", "A running loop", "A message on screen", "A database file" }, 0, "A class describes a kind of object."),
            new("What is an object?", new[] { "One thing made from a class blueprint", "A programming language", "A Visual Studio window", "A comment" }, 0, "An object is one instance created from a class."),
            new("What does `new Pet()` do?", new[] { "Creates a Pet object", "Deletes the Pet class", "Prints the word Pet", "Starts a loop" }, 0, "The new keyword creates an object from the class.")
        },
        "m10" => new()
        {
            new("Why save information in a file?", new[] { "To keep it after the program closes", "To make variables run faster", "To add colors to code", "To create a loop" }, 0, "A file can keep information after the app has closed."),
            new("What does `File.ReadAllText` do?", new[] { "Reads text from a file", "Creates a new variable type", "Shows a website", "Checks a loop" }, 0, "ReadAllText opens a text file and gives its contents back."),
            new("What is a good first step when you see an error?", new[] { "Read the message and check the line it names", "Delete the project", "Ignore it", "Turn off the computer" }, 0, "Error messages and line numbers give clues about what needs fixing.")
        },
        "m11" => new()
        {
            new("What does a breakpoint let you do?", new[] { "Pause your app on a chosen line", "Delete a method", "Change the code language", "Publish a website" }, 0, "A breakpoint pauses the program so you can inspect what is happening."),
            new("Which key steps through one line at a time in the lesson?", new[] { "F10", "F1", "F12", "Esc" }, 0, "F10 steps over one line while debugging in Visual Studio."),
            new("What does a test check?", new[] { "Whether code gives the expected result", "Whether the screen is bright", "Whether the computer is new", "Whether a file has a name" }, 0, "A test checks that a piece of code behaves as expected.")
        },
        "m12" => new()
        {
            new("What is ASP.NET Core used for in this lesson?", new[] { "Building websites", "Editing photos", "Making computer hardware", "Writing only spreadsheets" }, 0, "ASP.NET Core is a set of .NET tools for building web apps."),
            new("What does HTML describe?", new[] { "What is on a web page", "How to add numbers", "How to save a C# variable", "How to create a database" }, 0, "HTML describes the content and structure of a web page."),
            new("Where do you see your running website?", new[] { "In a web browser", "Inside the keyboard", "In a text file only", "In the Visual Studio installer" }, 0, "The browser displays the website so you can see your page.")
        },
        "m13" => new()
        {
            new("What does an API help apps do?", new[] { "Ask for and share information", "Change the computer screen", "Install an editor", "Create a keyboard" }, 0, "An API gives apps a way to communicate and share information."),
            new("What kind of information does the `/colors` example return?", new[] { "A list of color names", "A picture of a computer", "A password", "A Visual Studio project" }, 0, "The example returns an array of color names."),
            new("What is JSON?", new[] { "A text format used to share data", "A C# loop", "A Visual Studio button", "A kind of monitor" }, 0, "JSON is a common text format for data shared between apps.")
        },
        "m14" => new()
        {
            new("What is a good way to start a project?", new[] { "Build one small working part at a time", "Add every advanced feature immediately", "Skip testing and practice", "Wait until you know every C# word" }, 0, "Small finished steps make a project easier to learn and complete."),
            new("When should you learn databases and login?", new[] { "After you are comfortable with the basics", "Before writing any code", "Only before installing Visual Studio", "Never" }, 0, "Databases and login are good next topics after the basic building blocks."),
            new("What should you do when you meet a new coding word?", new[] { "Look it up and keep practicing", "Assume you cannot learn it", "Delete your app", "Stop using code" }, 0, "Learning new words as you meet them is a normal part of programming.")
        },
        _ => new()
    };

    private static List<CourseQuizQuestion> BuildQuiz() => new()
    {
        new("What is code?", new[] { "Instructions for a computer", "A computer screen", "A kind of internet connection", "A Visual Studio button" }, 0, "Code is a set of instructions written for a computer."),
        new("What does `Console.WriteLine` do?", new[] { "Deletes the program", "Shows a line of text", "Creates a website", "Saves a file" }, 1, "It prints the text you give it in the console window."),
        new("What can a variable do?", new[] { "Hold information while a program runs", "Turn off Visual Studio", "Fix every error", "Connect to Wi-Fi" }, 0, "A variable is a named place to keep a value."),
        new("What does `if` help your program do?", new[] { "Make a choice", "Repeat forever", "Save a file", "Create a class" }, 0, "An if statement checks whether something is true, then chooses what to do."),
        new("Why use a loop?", new[] { "To repeat instructions", "To change a password", "To open a browser", "To rename a file" }, 0, "A loop repeats instructions without making you copy the same code."),
        new("What is a method?", new[] { "A named group of instructions", "A list of files", "A computer brand", "A kind of number" }, 0, "A method is a reusable named job in your program."),
        new("What is a class?", new[] { "A blueprint for making objects", "A saved password", "An error message", "A type of loop" }, 0, "A class describes a kind of thing. An object is one thing made from that blueprint."),
        new("What is a browser used for in this course?", new[] { "Opening and viewing a web page", "Compiling every C# project", "Writing a database", "Changing a variable" }, 0, "The browser displays your website so you can see what you built."),
        new("What does an API help apps do?", new[] { "Share information", "Change screen brightness", "Install Visual Studio", "Print a book" }, 0, "An API gives apps a way to ask for and share information."),
        new("What should you do when you see an error?", new[] { "Read it, check the line, and try a small fix", "Give up immediately", "Delete the whole project", "Ignore every message" }, 0, "Errors are normal. Reading the message and checking the nearby code helps you learn to fix them.")
    };

    private static List<GlossaryTerm> BuildGlossary() => new()
    {
        new("API", "A way for two apps to ask for and share information."),
        new("Bug", "A mistake that makes a program behave differently than expected."),
        new("C#", "The programming language used in this course. Say 'C sharp'."),
        new("Class", "A blueprint that describes a kind of thing in your program."),
        new("Code", "Instructions written for a computer."),
        new("Console App", "A simple program that shows text in a window."),
        new(".NET", "A free Microsoft platform for building and running apps."),
        new("Loop", "Code that repeats instructions for you."),
        new("Method", "A named group of instructions that you can run when needed."),
        new("Object", "One thing made from a class blueprint."),
        new("Variable", "A named place to keep information while your program runs."),
        new("Visual Studio", "An app for writing, running, and checking code.")
    };
}

public sealed record CourseModule(string Id, int Number, string Stage, string Level, int Minutes, string Title, string Summary, string Icon, List<LessonSection> Sections)
{
    public List<CourseQuizQuestion> Test { get; init; } = new();
}
public sealed record CourseQuizQuestion(string Question, string[] Options, int CorrectIndex, string Explanation);
public sealed record GlossaryTerm(string Term, string Meaning);

public sealed class LessonSection
{
    public string Kind { get; init; } = "text";
    public string? Heading { get; init; }
    public string[] Paragraphs { get; init; } = Array.Empty<string>();
    public string[] Items { get; init; } = Array.Empty<string>();
    public CodeSample? Sample { get; init; }
    public string Tone { get; init; } = "note";
    public string? Title { get; init; }
    public string[] Headers { get; init; } = Array.Empty<string>();
    public string[][] Rows { get; init; } = Array.Empty<string[]>();

    public static LessonSection Text(string heading, params string[] paragraphs)
        => new() { Kind = "text", Heading = heading, Paragraphs = paragraphs };

    public static LessonSection Steps(string heading, params string[] items)
        => new() { Kind = "steps", Heading = heading, Items = items };

    public static LessonSection Code(string heading, string file, string language, string code, string? caption = null)
        => new() { Kind = "code", Heading = heading, Sample = new CodeSample(file, language, code, caption) };

    public static LessonSection Callout(string tone, string title, params string[] paragraphs)
        => new() { Kind = "callout", Tone = tone, Title = title, Paragraphs = paragraphs };

    public static LessonSection Table(string heading, string[] headers, params string[][] rows)
        => new() { Kind = "table", Heading = heading, Headers = headers, Rows = rows };

    public static LessonSection TryIt(string title, params string[] items)
        => new() { Kind = "try", Heading = "Try it yourself", Title = title, Items = items };
}

public sealed record CodeSample(string FileName, string Language, string Code, string? Caption = null);
