using dotnet.test.rerun.Analyzers.Filters;
using AwesomeAssertions;
using Xunit;

namespace dotnet_test_rerun.UnitTest.Analyzers;

public class TestFilterBuilderTests
{
    private const string NUnit = "executor://nunit3testexecutor/";
    private const string XUnit = "executor://xunit/VsTestRunner2/netcoreapp";
    private const string MSTest = "executor://mstestadapter/v2";

    private readonly TestFilterBuilder Builder = new();

    [Theory]
    // no parameters
    [InlineData(NUnit, "Ns.Class.Method", "Method", @"FullyQualifiedName=Ns.Class.Method")]
    [InlineData(XUnit, "Ns.Class.Method", "Ns.Class.Method", @"FullyQualifiedName=Ns.Class.Method")]
    [InlineData(MSTest, "Ns.Class.Method", "Method", @"FullyQualifiedName=Ns.Class.Method")]
    // numeric parameters
    [InlineData(NUnit, "Ns.Class.Method(1,2)", "Method(1,2)", @"FullyQualifiedName~Ns.Class.Method\(1,2\)")]
    [InlineData(XUnit, "Ns.Class.Method", "Ns.Class.Method(a: 1, b: 2)", @"FullyQualifiedName=Ns.Class.Method&DisplayName~a: 1, b: 2")]
    [InlineData(MSTest, "Ns.Class.Method", "Method (1,2)", @"FullyQualifiedName=Ns.Class.Method")]
    // string parameters with spaces and quotes
    [InlineData(NUnit, "Tests.Addresses.TestAddress(\"20a Manor Gardens NE10 8UZ\")", "TestAddress(\"20a Manor Gardens NE10 8UZ\")",
        @"FullyQualifiedName~Tests.Addresses.TestAddress\(%2220a Manor Gardens NE10 8UZ%22\)")]
    [InlineData(XUnit, "Ns.Class.Method", "Ns.Class.Method(value: \"a b\")", @"FullyQualifiedName=Ns.Class.Method&DisplayName~value: %22a b%22")]
    // empty parentheses
    [InlineData(NUnit, "Ns.Class.Method()", "Method()", @"FullyQualifiedName=Ns.Class.Method")]
    [InlineData(XUnit, "Ns.Class.Method", "Ns.Class.Method()", @"FullyQualifiedName=Ns.Class.Method")]
    // names with spaces
    [InlineData(NUnit, "Ns.Class.My Method", "My Method", @"FullyQualifiedName=Ns.Class.My\ Method")]
    [InlineData(XUnit, "Ns.Class.My Method", "Ns.Class.My Method", @"FullyQualifiedName=Ns.Class.My Method")]
    [InlineData(MSTest, "Ns.Class.My Method", "My Method", @"FullyQualifiedName=Ns.Class.My Method")]
    [InlineData("executor://yolodev/expecto", "always fails here", "always fails here", @"FullyQualifiedName=always fails here")]
    // VSTest's parser rejects \? \{ \}, the NUnit adapter needs them
    [InlineData(NUnit, "Ns.Class.Is{0}Ok?", "Is{0}Ok?", @"FullyQualifiedName=Ns.Class.Is\{0\}Ok\?")]
    [InlineData(XUnit, "Ns.Class.Is{0}Ok?", "Ns.Class.Is{0}Ok?", @"FullyQualifiedName=Ns.Class.Is{0}Ok?")]
    // generic methods
    [InlineData(XUnit, "Ns.Class.Method<T>", "Ns.Class.Method<T>(value: 1)", @"FullyQualifiedName=Ns.Class.Method<T>&DisplayName~value: 1")]
    // nested classes
    [InlineData(NUnit, "Ns.Outer+Inner.Method", "Method", @"FullyQualifiedName=Ns.Outer+Inner.Method")]
    // unknown framework falls back to the default strategy
    [InlineData("executor://other", "Ns.Class.Method", "Ns.Class.Method(1)", @"FullyQualifiedName=Ns.Class.Method&DisplayName~1")]
    public void BuildFilter(string adapter, string fullyQualifiedName, string testName, string expected)
        => Builder.BuildFilter(new FailedTest(fullyQualifiedName, testName, adapter)).Should().Be(expected);

    [Theory]
    // data row expanded at discovery: its own test case, selected by display name (#439)
    [InlineData("Method (\"CHECKLOT ABIT\")", "Method (\"CHECKLOT ABIT\")",
        @"FullyQualifiedName=Ns.Class.Method&Name=Method \(%22CHECKLOT ABIT%22\)")]
    [InlineData("Method (\"a=b|c\")", "Method (\"a=b|c\")", @"FullyQualifiedName=Ns.Class.Method&Name=Method \(%22a\=b\|c%22\)")]
    // data rows expanded at execution share one test case: rerun the whole method
    [InlineData("Method", "Method (\"CHECKLOT ABIT\")", @"FullyQualifiedName=Ns.Class.Method")]
    [InlineData(null, "Method (1,2)", @"FullyQualifiedName=Ns.Class.Method")]
    public void BuildFilter_MSTestDataRow(string? definitionName, string testName, string expected)
        => Builder.BuildFilter(new FailedTest("Ns.Class.Method", testName, MSTest, definitionName)).Should().Be(expected);

    [Theory]
    // theory case enumerated at discovery: exact display name, so x: 1 does not also rerun x: 10
    [InlineData("Ns.Class.Method(x: 1)", "Ns.Class.Method(x: 1)", @"FullyQualifiedName=Ns.Class.Method&DisplayName=Ns.Class.Method\(x: 1\)")]
    [InlineData("Ns.Class.Method(v: \"x=y|z\")", "Ns.Class.Method(v: \"x=y|z\")",
        @"FullyQualifiedName=Ns.Class.Method&DisplayName=Ns.Class.Method\(v: %22x\=y\|z%22\)")]
    // data not enumerated at discovery: the cases share one test case, rerun the whole theory
    [InlineData("Ns.Class.Method", "Ns.Class.Method(t: T1)", @"FullyQualifiedName=Ns.Class.Method")]
    public void BuildFilter_XUnitTheoryCase(string definitionName, string testName, string expected)
        => Builder.BuildFilter(new FailedTest("Ns.Class.Method", testName, XUnit, definitionName)).Should().Be(expected);
}
