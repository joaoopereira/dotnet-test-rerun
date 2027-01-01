using System.Text.RegularExpressions;

namespace dotnet.test.rerun.Analyzers.Filters;

/// <summary>
/// Escaping rules of dotnet test --filter values.
/// </summary>
public static class VsTestFilter
{
    /// <summary>
    /// Backslash-escapes the parentheses. VSTest's filter parser, used by xUnit, MSTest, Expecto and most
    /// other adapters, accepts a backslash only before \ ( ) &amp; | = ! ~ and throws on any other escape.
    /// </summary>
    public static string Escape(string value)
        => Regex.Replace(value, @"[()]", match => "\\" + match.Value);

    /// <summary>
    /// Backslash-escapes every character VSTest's filter parser treats as syntax, for a value that is
    /// free text (such as data row arguments).
    /// </summary>
    public static string EscapeValue(string value)
        => Regex.Replace(value, @"[\\()&|=!~]", match => "\\" + match.Value);

    /// <summary>
    /// The NUnit adapter parses the filter itself and also needs ? { } escaped.
    /// </summary>
    public static string EscapeNUnit(string value)
        => Regex.Replace(value, @"[()?{}]", match => "\\" + match.Value);

    /// <summary>
    /// A literal quote breaks the "dotnet test" command line: the filter is forwarded to MSBuild as the
    /// VSTestTestCaseFilter property, whose parser cannot handle raw quotes. MSBuild decodes %22 back to a
    /// literal quote before invoking VSTest, so the filter that VSTest evaluates still contains the quotes.
    /// </summary>
    public static string EncodeQuotes(string value)
        => value.Replace("\"", "%22");

    /// <summary>
    /// For a test assembly (.dll or .exe), dotnet test hands the filter to VSTest directly, without MSBuild,
    /// so nothing decodes %22: the literal quote must be passed instead.
    /// </summary>
    public static string? DecodeQuotes(string? value)
        => value?.Replace("%22", "\"");

    /// <summary>
    /// Exact match on the method, without parameters.
    /// </summary>
    public static string FullyQualifiedNameEquals(string fullyQualifiedName)
        => $"FullyQualifiedName={MethodName(fullyQualifiedName)}";

    /// <summary>
    /// Matches every test, used when a test run was aborted. "." works both as a contains (VSTest)
    /// and as a regex (NUnit).
    /// </summary>
    public const string MatchAll = "FullyQualifiedName~.";

    public static string MethodName(string fullyQualifiedName)
        => fullyQualifiedName.Split('(')[0];

    /// <summary>
    /// The text between the first parentheses, or null when there are no parameters.
    /// </summary>
    public static string? Parameters(string name)
    {
        var open = name.IndexOf('(');
        var close = name.IndexOf(')');
        if (open == -1 || close == -1 || close <= open)
            return null;

        var parameters = name.Substring(open + 1, close - open - 1);
        return string.IsNullOrWhiteSpace(parameters) ? null : parameters;
    }
}
