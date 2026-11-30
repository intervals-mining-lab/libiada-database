namespace Libiada.Web.Tests.Helpers;

using Libiada.Database.Helpers;
using Libiada.Database.Models.NcbiSequencesData;

[TestFixture(TestOf = typeof(NcbiResponseParser))]
public class NcbiResponseParserTests
{
    private readonly string TestDataFolderPath = Path.Join(TestContext.CurrentContext.TestDirectory, "TestData");

    [Test]
    public void GetIdsFromSearchFileTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, true);
        const int expectedSequencesCount = 2111;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }

    [Test]
    public void ExcludePartialInGetIdsFromFileTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result2.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, false);
        int expectedSequencesCount = 1447;
        const int partialSequences = 823;
        expectedSequencesCount -= partialSequences;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }

    [Test]
    public void FilterLengthInGetIdsFromFileTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result2.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, true, 5000, 100000);
        const int expectedSequencesCount = 122;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }

    [Test]
    public void FilterLengthAndExcludePartialFalseInGetIdsFromFileWithTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result2.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, false, 5000, 100000);
        const int expectedSequencesCount = 121;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }

    [Test]
    public void MaxLengthNoPartialInGetIdsFromFileTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result2.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, false, maxLength: 10000);
        const int expectedSequencesCount = 507;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }

    [Test]
    public void MaxLengthAndIncludeePartialInGetIdsFromFileTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result2.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, true, maxLength: 10000);
        const int expectedSequencesCount = 1330;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }

    [Test]
    public void MinLengthAndIncludePartialTrueInGetIdsFromFileTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result2.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, true, minLength: 30000);
        const int expectedSequencesCount = 115;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }
    [Test]
    public void MinLengthAndExcludePartialInGetIdsFromFileTest()
    {
        StreamReader txtReader = new(Path.Join(TestDataFolderPath, "nuccore_result2.txt"));
        string textFromFile = txtReader.ReadToEnd();
        string[] result = NcbiResponseParser.GetIdsFromNcbiSearchResults(textFromFile, false, minLength: 1000);
        const int expectedSequencesCount = 415;
        Assert.That(result, Has.Length.EqualTo(expectedSequencesCount));
    }

    [Test]
    public void ParseESearchResponseTest()
    {
        string response = File.ReadAllText(Path.Join(TestDataFolderPath, "eSearchResponseExample.json"));

        (string ncbiWebEnvironment, string queryKey) = NcbiResponseParser.ParseESearchResponse(response);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ncbiWebEnvironment, Is.EqualTo("MCID_6b0c4493a8380136b70e6942"));
            Assert.That(queryKey, Is.EqualTo("1"));
        }
    }

    [Test]
    public void ParseESummaryResponseTest()
    {
        string response = File.ReadAllText(Path.Join(TestDataFolderPath, "eSummaryResponseExample.json"));

        List<ESummaryResult> results = NcbiResponseParser.ParseESummaryResponse(response);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(results, Has.Count.EqualTo(3));
            Assert.That(results[0].Title, Is.EqualTo("Pinus aristata isolate aris04 plastid, complete genome"));
            Assert.That(results[0].AccessionVersion, Is.EqualTo("NC_039809.1"));
            Assert.That(results[0].UpdateDate, Is.EqualTo(new DateOnly(2023, 4, 3)));
            Assert.That(results[0].Completeness, Is.EqualTo("complete"));
            Assert.That(results[0].Organism, Is.EqualTo("Pinus aristata"));
            Assert.That(results[2].Title, Is.EqualTo("Pinus aristata chloroplast, partial genome"));
            Assert.That(results[2].AccessionVersion, Is.EqualTo("FJ899567.2"));
            Assert.That(results[2].UpdateDate, Is.EqualTo(new DateOnly(2016, 07, 25)));
            Assert.That(results[2].Completeness, Is.Null);
            Assert.That(results[2].Organism, Is.EqualTo("Pinus aristata"));
        }
    }

    [Test]
    public void ParseEPostResponseTest()
    {
        // TODO: add actual Epost respose as test data
        (string ncbiWebEnvironment, string queryKey) = NcbiResponseParser.ParseEPostResponse(
            "<ePostResult><QueryKey>2</QueryKey><WebEnv>NCID_1</WebEnv></ePostResult>");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ncbiWebEnvironment, Is.EqualTo("NCID_1"));
            Assert.That(queryKey, Is.EqualTo("2"));
        }
    }
}
