namespace CSharpMasteryHub.Pages.CompanySuite;

public sealed record CompanySuiteStep(
    int Number,
    string Title,
    string Where,
    string Why,
    string File,
    string Language,
    string Code,
    bool IsNewFile = false);

public static partial class CompanySuiteContent
{
    public static List<CompanySuiteStep> GetSteps(int project)
    {
        var steps = Build(project);
        for (var i = 0; i < steps.Count; i++)
            steps[i] = steps[i] with { Number = i + 1 };
        return steps;
    }

    private static List<CompanySuiteStep> Build(int project) => project switch
    {
        1 => Project1(),
        2 => Project2(),
        3 => Project3(),
        4 => Project4(),
        5 => Project5(),
        6 => Project6(),
        7 => Project7(),
        8 => Project8(),
        9 => Project9(),
        10 => Project10(),
        _ => new List<CompanySuiteStep>()
    };

    private static CompanySuiteStep S(string title, string where, string why, string file, string lang, string code, bool isNew = false)
        => new(0, title, where, why, file, lang, code.TrimEnd(), isNew);
}
