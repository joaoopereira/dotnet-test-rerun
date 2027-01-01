namespace dotnet.test.rerun.Analyzers.Filters;

/// <summary>
/// MSTest selects a data row by its display name (the Name property), but only when the row is its own
/// test case, i.e. MSTest expanded the data at discovery. Then the definition is named like the result.
/// Otherwise the whole test method is rerun.
/// </summary>
public class MSTestFilterStrategy : ITestFilterStrategy
{
    public bool CanHandle(string adapterTypeName)
        => adapterTypeName.Contains("mstest", StringComparison.OrdinalIgnoreCase);

    public string BuildFilter(FailedTest test)
    {
        var filter = VsTestFilter.Escape(VsTestFilter.FullyQualifiedNameEquals(test.FullyQualifiedName));
        return test.DefinitionName == test.TestName && VsTestFilter.Parameters(test.TestName) is not null
            ? $"{filter}&Name={VsTestFilter.EscapeValue(VsTestFilter.EncodeQuotes(test.TestName))}"
            : filter;
    }
}
