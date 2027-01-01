namespace dotnet.test.rerun.Analyzers.Filters;

/// <summary>
/// xUnit and other frameworks: the FullyQualifiedName has no parameters, so a parameterised test case
/// is selected by its exact DisplayName. That only works when the case is its own test case (xUnit enumerated
/// the data at discovery), which the TRX shows by naming the definition like the result; otherwise the
/// cases share one test case and the whole theory is rerun.
/// </summary>
public class DefaultFilterStrategy : ITestFilterStrategy
{
    public bool CanHandle(string adapterTypeName) => true;

    public string BuildFilter(FailedTest test)
    {
        var fullyQualifiedName = VsTestFilter.FullyQualifiedNameEquals(test.FullyQualifiedName);
        var parameters = VsTestFilter.Parameters(test.TestName);
        if (parameters is null)
            return VsTestFilter.Escape(fullyQualifiedName);

        // No definition in the TRX: fall back to matching the parameters.
        if (test.DefinitionName is null)
            return VsTestFilter.Escape($"{fullyQualifiedName}&DisplayName~{VsTestFilter.EncodeQuotes(parameters)}");

        return test.DefinitionName == test.TestName
            ? $"{VsTestFilter.Escape(fullyQualifiedName)}&DisplayName={VsTestFilter.EscapeValue(VsTestFilter.EncodeQuotes(test.TestName))}"
            : VsTestFilter.Escape(fullyQualifiedName);
    }
}
