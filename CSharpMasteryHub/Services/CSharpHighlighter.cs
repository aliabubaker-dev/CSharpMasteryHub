using System.Net;
using System.Text;

namespace CSharpMasteryHub.Services;

/// <summary>
/// Turns plain code snippets into Visual Studio Dark+/Light+ colored HTML.
/// Every character is HTML-encoded before being wrapped in a span, so the
/// output is safe to render with Html.Raw.
/// </summary>
public static class CSharpHighlighter
{
    private static readonly HashSet<string> ControlKeywords = new(StringComparer.Ordinal)
    {
        "if", "else", "for", "foreach", "while", "do", "switch", "case", "default",
        "return", "break", "continue", "new", "await", "using", "yield", "throw",
        "try", "catch", "finally", "in", "is", "as", "goto", "when", "and", "or", "not"
    };

    private static readonly HashSet<string> TypeKeywords = new(StringComparer.Ordinal)
    {
        "int", "string", "bool", "double", "decimal", "float", "long", "short", "byte",
        "char", "object", "void", "var", "class", "struct", "interface", "record",
        "enum", "namespace", "public", "private", "protected", "internal", "static",
        "readonly", "sealed", "abstract", "virtual", "override", "async", "get", "set",
        "init", "true", "false", "null", "this", "base", "const", "event", "delegate",
        "operator", "implicit", "explicit", "params", "ref", "out", "in", "where"
    };

    private static readonly HashSet<string> FrameworkTypes = new(StringComparer.Ordinal)
    {
        "Console", "String", "List", "Dictionary", "HashSet", "Queue", "Stack",
        "Array", "Math", "Convert", "DateTime", "TimeSpan", "File", "Directory",
        "Path", "StreamReader", "StreamWriter", "JsonSerializer", "Task", "Exception",
        "ArgumentException", "InvalidOperationException", "HttpRequest", "HttpResponse",
        "CancellationToken", "IEnumerable", "IList", "StringBuilder", "Random",
        "WebApplication", "DbContext", "DbSet", "ILogger", "Results", "TypedResults",
        "MinimalApi", "HttpClient", "Environment", "Guid", "Decimal", "Int32"
    };

    /// <summary>
    /// Formats short prose with `inline code` and **bold**, safely HTML-encoded.
    /// </summary>
    public static string Inline(string text)
    {
        string encoded = WebUtility.HtmlEncode(text ?? string.Empty)
            .Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "<br />");
        encoded = System.Text.RegularExpressions.Regex.Replace(
            encoded,
            "`([^`]+)`",
            "<code>$1</code>");
        encoded = System.Text.RegularExpressions.Regex.Replace(
            encoded,
            "\\*\\*([^*]+)\\*\\*",
            "<strong>$1</strong>");
        return encoded;
    }

    public static string Render(string code, string language = "csharp")
    {
        var sb = new StringBuilder();
        sb.Append("<pre class=\"vs-pre\"><code>");

        var lines = (code ?? string.Empty).Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
        bool inBlockComment = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            sb.Append("<span class=\"vs-line\"><span class=\"vs-ln\" aria-hidden=\"true\">")
              .Append(i + 1)
              .Append("</span><span class=\"vs-code\">");

            switch (language)
            {
                case "terminal":
                case "bash":
                    AppendTerminal(sb, line);
                    break;
                case "xml":
                case "html":
                    AppendXml(sb, line);
                    break;
                case "json":
                    AppendJson(sb, line);
                    break;
                default:
                    AppendCSharp(sb, line, ref inBlockComment);
                    break;
            }

            sb.Append("</span></span>");
        }

        sb.Append("</code></pre>");
        return sb.ToString();
    }

    private static void Span(StringBuilder sb, string css, string text)
    {
        if (text.Length == 0) return;
        sb.Append("<span class=\"").Append(css).Append("\">")
          .Append(WebUtility.HtmlEncode(text))
          .Append("</span>");
    }

    private static bool IsIdentStart(char c) => char.IsLetter(c) || c == '_' || c == '@';
    private static bool IsIdentPart(char c) => char.IsLetterOrDigit(c) || c == '_';

    private static void AppendCSharp(StringBuilder sb, string line, ref bool inBlockComment)
    {
        int i = 0;
        while (i < line.Length)
        {
            if (inBlockComment)
            {
                int end = line.IndexOf("*/", i, StringComparison.Ordinal);
                if (end < 0)
                {
                    Span(sb, "vs-comment", line.Substring(i));
                    return;
                }
                Span(sb, "vs-comment", line.Substring(i, end + 2 - i));
                i = end + 2;
                inBlockComment = false;
                continue;
            }

            char c = line[i];

            // Line comment
            if (c == '/' && i + 1 < line.Length && line[i + 1] == '/')
            {
                Span(sb, "vs-comment", line.Substring(i));
                return;
            }

            // Block comment
            if (c == '/' && i + 1 < line.Length && line[i + 1] == '*')
            {
                int end = line.IndexOf("*/", i + 2, StringComparison.Ordinal);
                if (end < 0)
                {
                    Span(sb, "vs-comment", line.Substring(i));
                    inBlockComment = true;
                    return;
                }
                Span(sb, "vs-comment", line.Substring(i, end + 2 - i));
                i = end + 2;
                continue;
            }

            // Raw string literal """ ... """
            if (c == '"' && i + 2 < line.Length && line[i + 1] == '"' && line[i + 2] == '"')
            {
                int close = line.IndexOf("\"\"\"", i + 3, StringComparison.Ordinal);
                if (close < 0)
                {
                    Span(sb, "vs-string", line.Substring(i));
                    return;
                }
                Span(sb, "vs-string", line.Substring(i, close + 3 - i));
                i = close + 3;
                continue;
            }

            // Regular / verbatim / interpolated string
            if (c == '"' || c == '\'')
            {
                bool interpolated = c == '"' && i > 0 && line[i - 1] == '$';
                char quote = c;
                int start = i;
                i++;
                while (i < line.Length)
                {
                    if (line[i] == '\\' && i + 1 < line.Length) { i += 2; continue; }
                    if (line[i] == quote)
                    {
                        if (quote == '"' && i + 1 < line.Length && line[i + 1] == '"') { i += 2; continue; }
                        i++;
                        break;
                    }
                    i++;
                }

                string literal = line.Substring(start, i - start);
                if (interpolated && literal.Contains('{'))
                {
                    int cursor = 0;
                    while (cursor < literal.Length)
                    {
                        int open = literal.IndexOf('{', cursor);
                        if (open < 0) { Span(sb, "vs-string", literal.Substring(cursor)); break; }
                        if (open > cursor) Span(sb, "vs-string", literal.Substring(cursor, open - cursor));
                        int close = literal.IndexOf('}', open + 1);
                        if (close < 0) { Span(sb, "vs-string", literal.Substring(open)); break; }
                        // Highlight the simple identifier / expression inside { ... }
                        string expr = literal.Substring(open, close + 1 - open);
                        Span(sb, "vs-interp", expr);
                        cursor = close + 1;
                    }
                }
                else Span(sb, "vs-string", literal);
                continue;
            }

            // Number
            if (char.IsDigit(c))
            {
                int start = i++;
                while (i < line.Length && (char.IsLetterOrDigit(line[i]) || line[i] == '.' || line[i] == '_')) i++;
                Span(sb, "vs-number", line.Substring(start, i - start));
                continue;
            }

            // Preprocessor / directive
            if (c == '#' && (i == 0 || char.IsWhiteSpace(line[i - 1])))
            {
                Span(sb, "vs-preproc", line.Substring(i));
                return;
            }

            // Identifier / keyword
            if (IsIdentStart(c))
            {
                int start = i++;
                while (i < line.Length && IsIdentPart(line[i])) i++;
                string word = line.Substring(start, i - start);
                string bare = word.TrimStart('@');

                int look = i;
                while (look < line.Length && char.IsWhiteSpace(line[look])) look++;
                bool followedByParen = look < line.Length && line[look] == '(';

                string cls;
                if (ControlKeywords.Contains(bare)) cls = "vs-control";
                else if (TypeKeywords.Contains(bare)) cls = "vs-keyword";
                else if (FrameworkTypes.Contains(bare)) cls = "vs-type";
                else if (followedByParen) cls = "vs-method";
                else cls = "vs-ident";

                Span(sb, cls, word);
                continue;
            }

            int pStart = i;
            i++;
            Span(sb, "vs-punc", line.Substring(pStart, 1));
        }
    }

    private static void AppendTerminal(StringBuilder sb, string line)
    {
        string trimmed = line.TrimStart();
        if (trimmed.StartsWith('#'))
        {
            Span(sb, "vs-comment", line);
            return;
        }

        int i = 0;
        bool firstWord = true;
        while (i < line.Length)
        {
            char c = line[i];
            if (c == '"' || c == '\'')
            {
                int start = i++;
                while (i < line.Length && line[i] != c) i++;
                if (i < line.Length) i++;
                Span(sb, "vs-string", line.Substring(start, i - start));
                continue;
            }
            if (c == '-' && i + 1 < line.Length && (line[i + 1] == '-' || char.IsLetter(line[i + 1])))
            {
                int start = i++;
                while (i < line.Length && (char.IsLetterOrDigit(line[i]) || line[i] == '-')) i++;
                Span(sb, "vs-param", line.Substring(start, i - start));
                continue;
            }
            if (IsIdentStart(c) || char.IsDigit(c))
            {
                int start = i++;
                while (i < line.Length && (IsIdentPart(line[i]) || line[i] == '.' || line[i] == '/' || line[i] == ':')) i++;
                string word = line.Substring(start, i - start);
                Span(sb, firstWord && trimmed == line ? "vs-exe" : (word.Contains('/') || word.Contains('.') ? "vs-type" : "vs-ident"), word);
                firstWord = false;
                continue;
            }
            int p = i;
            i++;
            Span(sb, "vs-punc", line.Substring(p, 1));
        }
    }

    private static void AppendXml(StringBuilder sb, string line)
    {
        int i = 0;
        while (i < line.Length)
        {
            if (line[i] == '<' && i + 3 < line.Length && line.Substring(i, 4) == "<!--")
            {
                int end = line.IndexOf("-->", i + 4, StringComparison.Ordinal);
                if (end < 0) { Span(sb, "vs-comment", line.Substring(i)); return; }
                Span(sb, "vs-comment", line.Substring(i, end + 3 - i));
                i = end + 3;
                continue;
            }
            if (line[i] == '<')
            {
                int start = i++;
                while (i < line.Length && (char.IsLetterOrDigit(line[i]) || line[i] == '-' || line[i] == '.' || line[i] == ':')) i++;
                Span(sb, "vs-xml-tag", line.Substring(start, i - start));
                continue;
            }
            if (line[i] == '"' || line[i] == '\'')
            {
                char q = line[i];
                int start = i++;
                while (i < line.Length && line[i] != q) i++;
                if (i < line.Length) i++;
                Span(sb, "vs-string", line.Substring(start, i - start));
                continue;
            }
            if (IsIdentStart(line[i]))
            {
                int start = i++;
                while (i < line.Length && (IsIdentPart(line[i]) || line[i] == '-' || line[i] == '.')) i++;
                Span(sb, "vs-xml-attr", line.Substring(start, i - start));
                continue;
            }
            int p = i;
            i++;
            Span(sb, "vs-punc", line.Substring(p, 1));
        }
    }

    private static void AppendJson(StringBuilder sb, string line)
    {
        int i = 0;
        while (i < line.Length)
        {
            char c = line[i];
            if (c == '"')
            {
                int start = i++;
                while (i < line.Length)
                {
                    if (line[i] == '\\' && i + 1 < line.Length) { i += 2; continue; }
                    if (line[i] == '"') { i++; break; }
                    i++;
                }
                int look = i;
                while (look < line.Length && char.IsWhiteSpace(line[look])) look++;
                bool isKey = look < line.Length && line[look] == ':';
                Span(sb, isKey ? "vs-json-key" : "vs-string", line.Substring(start, i - start));
                continue;
            }
            if (char.IsDigit(c))
            {
                int start = i++;
                while (i < line.Length && (char.IsLetterOrDigit(line[i]) || line[i] == '.' || line[i] == '-')) i++;
                Span(sb, "vs-number", line.Substring(start, i - start));
                continue;
            }
            if (IsIdentStart(c))
            {
                int start = i++;
                while (i < line.Length && IsIdentPart(line[i])) i++;
                string word = line.Substring(start, i - start);
                Span(sb, word is "true" or "false" or "null" ? "vs-keyword" : "vs-ident", word);
                continue;
            }
            int p = i;
            i++;
            Span(sb, "vs-punc", line.Substring(p, 1));
        }
    }
}
