namespace dotnet.test.rerun.Analyzers.Filters;

/// <summary>
/// NUnit includes the parameters in the FullyQualifiedName, so a parameterised test case is selected with
/// the ~ (contains) operator on the full name, quotes included.
/// </summary>
public class NUnitFilterStrategy : ITestFilterStrategy
{
    public bool CanHandle(string adapterTypeName)
        => adapterTypeName.Contains("nunit", StringComparison.OrdinalIgnoreCase);

    public string BuildFilter(FailedTest test)
        => VsTestFilter.EscapeNUnit(HasParameters(test.FullyQualifiedName)
            ? $"FullyQualifiedName~{VsTestFilter.EncodeQuotes(test.FullyQualifiedName)}"
            // NUnit's filter parser splits words on unescaped spaces (#239); VSTest's parser rejects "\ " (#435).
            : VsTestFilter.FullyQualifiedNameEquals(test.FullyQualifiedName).Replace(" ", "\\ "));

    private static bool HasParameters(string fullyQualifiedName)
    {
        var open = fullyQualifiedName.IndexOf('(');
        var close = fullyQualifiedName.IndexOf(')');
        return open > 0 && close > open + 1;
    }
}
