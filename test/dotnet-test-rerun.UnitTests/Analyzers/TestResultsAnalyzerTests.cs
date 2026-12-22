using System.IO.Abstractions;
using dotnet_test_rerun.Common.Utilities;
using dotnet.test.rerun.Analyzers;
using dotnet.test.rerun.Analyzers.Filters;
using dotnet.test.rerun.Logging;
using AwesomeAssertions;
using NSubstitute;
using Xunit;

namespace dotnet_test_rerun.UnitTest.Analyzers;

public class TestResultsAnalyzerTests
{
    private static readonly IFileSystem FileSystem = new FileSystem();
    private static readonly ILogger Logger = new Logger();

    private TestResultsAnalyzer TestResultsAnalyzer = new (Logger);
    private readonly IDirectoryInfo ResultsDirectory = FileSystem.DirectoryInfo.New("../../../Fixtures/RerunCommand/");

    [Fact]
    public void GetFailedTestsFilter_XUnit_NoFailedTests_ReturnEmpty()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithAllTestsPassing.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.Should().HaveCount(0);
    }
    
    [Fact]
    public void GetFailedTestsFilter_XUnit_OneFailedTest_ReturnOne()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithOneFailedTest.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=XUnitExample.SimpleTest.SimpleStringCompare");
        result.TotalTests.Should().Be(5);
    }
    
    [Fact]
    public void GetFailedTestsFilter_XUnit_SeveralFailedTest_ReturnSeveral()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithSeveralFailedTests.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be(
            @"FullyQualifiedName=XUnitExample.UnitTest1.SimpleNumberCompare&DisplayName=XUnitExample.UnitTest1.SimpleNumberCompare\(number: 1\) | " +
            "FullyQualifiedName=XUnitExample.UnitTest1.SimpleStringCompare | " +
            @"FullyQualifiedName=XUnitExample.UnitTest1.SimpleNumberCompare&DisplayName=XUnitExample.UnitTest1.SimpleNumberCompare\(number: 3\) | " +
            @"FullyQualifiedName=XUnitExample.UnitTest1.SimpleNumberCompare&DisplayName=XUnitExample.UnitTest1.SimpleNumberCompare\(number: 4\)");
    }
    
    [Fact]
    public void GetFailedTestsFilter_XUnit_TestNameWithSpaces_KeepsSpaces()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithSpaceInTestName.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=XUnitExample.My Test Class.My Test Method");
    }
    
    [Fact]
    public void GetFailedTestsFilter_NUnit_NoFailedTests_ReturnEmpty()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithAllTestsPassing.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.Should().HaveCount(0);
    }
    
    [Fact]
    public void GetFailedTestsFilter_NUnit_OneFailedTest_ReturnOne()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithOneFailedTest.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=NUnitTestExample.Tests.SimpleStringCompare");
    }
    
    [Fact]
    public void GetFailedTestsFilter_NUnit_OneFailedTest_WithSameNameAsPassed_ReturnOne()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithOneFailedTestWithSameName.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=NUnitTestExample.Tests.SimpleStringCompare");
    }
    
    [Fact]
    public void GetFailedTestsFilter_NUnit_SeveralFailedTest_ReturnSeveral()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithSeveralFailedTests.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=NUnitTestExample.Tests.SimpleStringCompare | FullyQualifiedName~NUnitTestExample.Tests.SimpleNumberCompare\\(1,2\\) | FullyQualifiedName~NUnitTestExample.Tests.SimpleNumberCompare\\(3,2\\) | FullyQualifiedName~NUnitTestExample.Tests.SimpleNumberCompare\\(4,2\\)");
    }
    
    [Fact]
    public void GetFailedTestsFilter_NUnit_FailedTestWithStringParameter_KeepsQuotesEscaped()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithStringParameterFailedTest.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        // The quotes surrounding the string parameter must be preserved (percent-encoded as %22 so they survive
        // the "dotnet test" command line, which forwards --filter to MSBuild's VSTestTestCaseFilter property
        // and cannot handle raw quote characters) so the filter matches the actual FullyQualifiedName, which
        // includes the quotes around the string parameter.
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName~Tests.Addresses.TestAddress\\(%2220a Manor Gardens NE10 8UZ%22\\)");
    }
    
    [Fact]
    public void GetFailedTestsFilter_MsTest_NoFailedTests_ReturnEmpty()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("MsTestTrxFileWithAllTestsPassing.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.Should().HaveCount(0);
    }
    
    [Fact]
    public void GetFailedTestsFilter_MsTest_OneFailedTest_ReturnOne()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("MsTestTrxFileWithOneFailedTest.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=MSTestExample.UnitTest1.SimpleStringCompare");
    }
    
    [Fact]
    public void GetFailedTestsFilter_MsTest_SeveralFailedTest_ReturnSeveral()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("MsTestTrxFileWithSeveralFailedTests.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        // the passing data row (2,2) is not rerun (#439)
        result.Filters.ElementAt(0).Value.Filter.Should().Be(
            @"FullyQualifiedName=MSTestExample.UnitTest1.SimpleNumberCompare&Name=SimpleNumberCompare \(1,2\) | " +
            "FullyQualifiedName=MSTestExample.UnitTest1.SimpleStringCompare | " +
            @"FullyQualifiedName=MSTestExample.UnitTest1.SimpleNumberCompare&Name=SimpleNumberCompare \(3,2\) | " +
            @"FullyQualifiedName=MSTestExample.UnitTest1.SimpleNumberCompare&Name=SimpleNumberCompare \(4,2\)");
    }
    
    [Fact]
    public void GetTrxFiles_FromValidDirectory_ReturnFile()
    {
        //Arrange
        DateTime start = DateTime.MinValue;
        var testDirPath = TestUtilities.GetTmpDirectory();
        IDirectoryInfo testDir = FileSystem.DirectoryInfo.New(testDirPath);
        TestUtilities.CopyFixtureFile("RerunCommand", "XUnitTrxFileWithSeveralFailedTests.trx", new DirectoryInfo(testDirPath));
        
        //Act
        var result = TestResultsAnalyzer.GetTrxFiles(testDir, start);

        //Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result[0].Name.Should().Be("XUnitTrxFileWithSeveralFailedTests.trx");
    }
    
    
    [Fact]
    public void GetTrxFiles_FromValidDirectory_ReturnFiles()
    {
        //Act
        var result = TestResultsAnalyzer.GetTrxFiles(ResultsDirectory, DateTime.MinValue);

        //Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(15);
    }
    
    [Fact]
    public void GetTrxFiles_FromDirectoryWithoutFiles_ReturnNoFile()
    {
        //Arrange
        IDirectoryInfo dir = FileSystem.DirectoryInfo.New(".");
        DateTime start = DateTime.MinValue;
        
        //Act
        var result = TestResultsAnalyzer.GetTrxFiles(dir, start);

        //Assert
        result.Should().BeEmpty();
    }
    
    [Fact]
    public void GetFailedTestsFilter_MsTest_NoFailedTests_WithTwoFiles_ReturnEmpty()
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles("MsTestTrxFileWithAllTestsPassing.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile!, trxFile!});

        //Assert
        result.Filters.Should().HaveCount(0);
    }
    
    [Fact]
    public void GetFailedTestsFilter_NUnit_FailedTests_InTwoFiles_ReturnAll()
    {
        //Arrange
        var firstTrxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithOneFailedTest.trx").OrderBy(f => f.Name).LastOrDefault();
        var secondTrxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithSeveralFailedTests.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { firstTrxFile!, secondTrxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=NUnitTestExample.Tests.SimpleStringCompare | FullyQualifiedName=NUnitTestExample.Tests.SimpleStringCompare | FullyQualifiedName~NUnitTestExample.Tests.SimpleNumberCompare\\(1,2\\) | FullyQualifiedName~NUnitTestExample.Tests.SimpleNumberCompare\\(3,2\\) | FullyQualifiedName~NUnitTestExample.Tests.SimpleNumberCompare\\(4,2\\)");
        result.TotalTests.Should().Be(10);
    }
    
    [Fact]
    public void GetFailedTestsFilter_NUnit_OneFileWithFailing_AnotherWithPassing_ReturnOne()
    {
        //Arrange
        var firstTrxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithOneFailedTest.trx").OrderBy(f => f.Name).LastOrDefault();
        var secondTrxFile = ResultsDirectory.EnumerateFiles("NUnitTrxFileWithAllTestsPassing.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { firstTrxFile!, secondTrxFile!});

        //Assert
        result.Filters.ElementAt(0).Key.Should().Be("net6.0");
        result.Filters.ElementAt(0).Value.Filter.Should().Be("FullyQualifiedName=NUnitTestExample.Tests.SimpleStringCompare");
    }

    [Fact]
    public void GetTrxFiles_NonExistentDirectory_ReturnsEmptyArray()
    {
        //Arrange
        var nonExistentDir = FileSystem.DirectoryInfo.New("/tmp/non-existent-directory-12345");

        //Act
        var result = TestResultsAnalyzer.GetTrxFiles(nonExistentDir, DateTime.MinValue);

        //Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void GetTrxFiles_ExistingDirectoryNoTrxFiles_ReturnsEmptyArray()
    {
        //Arrange
        var tempDir = TestUtilities.GetTmpDirectory();
        try
        {
            var dir = FileSystem.DirectoryInfo.New(tempDir);

            //Act
            var result = TestResultsAnalyzer.GetTrxFiles(dir, DateTime.MinValue);

            //Assert
            result.Should().BeEmpty();
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }
    
    [Theory]
    [InlineData("XUnitTrxFileWithAbortedRun.trx")]
    // Real VSTest output: ResultSummary outcome "Failed", the crash only in a RunInfo, and no test definitions (#294)
    [InlineData("XUnitTrxFileWithTestHostCrash.trx")]
    public void GetFailedTestsFilter_AbortedRun_RerunsAllTests(string fileName)
    {
        //Arrange
        var trxFile = ResultsDirectory.EnumerateFiles(fileName).Single();

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile });

        //Assert
        result.HasTestsToReRun.Should().BeTrue();
        result.Filters.Should().ContainSingle().Which.Value.Filter.Should().Be(VsTestFilter.MatchAll);
    }

    [Fact]
    public void LogTestResults_XUnit_AllTestsPassing_LogsEachTestAsPassed()
    {
        //Arrange
        var logger = Substitute.For<ILogger>();
        var testResultsAnalyzer = new TestResultsAnalyzer(logger);
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithAllTestsPassing.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        testResultsAnalyzer.LogTestResults(new[] { trxFile! });

        //Assert
        logger.DidNotReceive().TestResult(Arg.Any<string>(), false, Arg.Any<string?>(), Arg.Any<string?>());
        logger.Received().TestResult("XUnitExample.SimpleTest.SimpleStringCompare", true, null, null);
    }

    [Fact]
    public void LogTestResults_XUnit_OneFailedTest_LogsTheFailedTestWithErrorInfo()
    {
        //Arrange
        var logger = Substitute.For<ILogger>();
        var testResultsAnalyzer = new TestResultsAnalyzer(logger);
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithOneFailedTest.trx").OrderBy(f => f.Name).LastOrDefault();

        //Act
        testResultsAnalyzer.LogTestResults(new[] { trxFile! });

        //Assert
        logger.Received(1).TestResult("XUnitExample.SimpleTest.SimpleStringCompare", false,
            Arg.Is<string?>(msg => msg!.Contains("Assert.Equal() Failure")), Arg.Any<string?>());
        logger.Received(1).TestResult("XUnitExample.SimpleTest.SimpleNumberCompare(number: 1, expectedNumber: 1)", true, null, null);
    }

    [Fact]
    public void GetFailedTestsFilter_TestHostFailedToLaunch_ReturnsNothingToRerun()
    {
        //Arrange: real TRX written when the testhost could not start (missing runtime): no results, no definitions
        var logger = Substitute.For<ILogger>();
        var testResultsAnalyzer = new TestResultsAnalyzer(logger);
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithTestHostLaunchFailure.trx").Single();

        //Act
        var result = testResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile });

        //Assert
        result.HasTestsToReRun.Should().BeFalse();
        result.TotalTests.Should().Be(0);
        logger.Received(1).Warning($"No tests found with the Outcome Failed in file {trxFile.Name}");
    }

    [Fact]
    public void LogTestResults_TestHostFailedToLaunch_LogsNothing()
    {
        //Arrange
        var logger = Substitute.For<ILogger>();
        var testResultsAnalyzer = new TestResultsAnalyzer(logger);
        var trxFile = ResultsDirectory.EnumerateFiles("XUnitTrxFileWithTestHostLaunchFailure.trx").Single();

        //Act
        testResultsAnalyzer.LogTestResults(new[] { trxFile });

        //Assert
        logger.DidNotReceiveWithAnyArgs().TestResult(default!, default);
    }

    [Fact]
    public void GetFailedTestsFilter_AbortedRunWithoutTestDefinitions_RerunsAllTests()
    {
        //Arrange
        var logger = Substitute.For<ILogger>();
        var testResultsAnalyzer = new TestResultsAnalyzer(logger);
        var trxFile = WriteTrx("""
            <TestRun>
              <ResultSummary outcome="Aborted"><Counters total="0" /></ResultSummary>
            </TestRun>
            """);

        //Act
        var result = testResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile });

        //Assert
        // The crash may have hit before any test finished, so the whole run is rerun
        result.HasTestsToReRun.Should().BeTrue();
        logger.Received(1).Warning($"Test run was aborted in file {trxFile.Name}. Will rerun all tests of this run.");
    }

    [Fact]
    public void GetFailedTestsFilter_ResultWithoutTestDefinition_UsesTheResultTestName()
    {
        //Arrange
        var trxFile = WriteTrx("""
            <TestRun>
              <Results>
                <UnitTestResult testId="unknown-id" testName="Ns.Tests.Method" outcome="Failed" />
              </Results>
            </TestRun>
            """);

        //Act
        var result = TestResultsAnalyzer.GetFailedTestsFilter(new[] { trxFile });

        //Assert
        result.TotalTests.Should().Be(0);
        result.Filters.Should().ContainSingle();
        result.Filters.Single().Key.Should().Be(dotnet.test.rerun.Domain.TestFilter.NoFrameworkName);
        result.Filters.Single().Value.Filter.Should().Be("FullyQualifiedName=Ns.Tests.Method");
    }

    [Fact]
    public void LogTestResults_ResultWithoutTestDefinition_LogsTheResultTestName()
    {
        //Arrange
        var logger = Substitute.For<ILogger>();
        var testResultsAnalyzer = new TestResultsAnalyzer(logger);
        var trxFile = WriteTrx("""
            <TestRun>
              <Results>
                <UnitTestResult testId="unknown-id" testName="Ns.Tests.Method(x: 1)" outcome="Passed" />
              </Results>
            </TestRun>
            """);

        //Act
        testResultsAnalyzer.LogTestResults(new[] { trxFile });

        //Assert
        logger.Received(1).TestResult("Ns.Tests.Method(x: 1)", true, null, null);
    }

    private static IFileInfo WriteTrx(string content)
    {
        var path = Path.Combine(TestUtilities.GetTmpDirectory(), "results.trx");
        File.WriteAllText(path, content);
        return FileSystem.FileInfo.New(path);
    }
}
