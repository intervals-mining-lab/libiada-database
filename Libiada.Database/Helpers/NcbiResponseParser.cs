namespace Libiada.Database.Helpers;

using Libiada.Database.Models.NcbiSequencesData;

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Xml;

public static class NcbiResponseParser
{
    private static readonly JsonSerializerOptions NcbiJsonOptions = new()
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    /// <summary>
    /// Parses the eSearch response.
    /// </summary>
    /// <param name="eSearchResponseString">
    /// The eSearch response string.
    /// </param>
    /// <returns>
    /// Tuple containing ncbi web environment and query key as <see cref="string"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown if invalid eSearch response is provided.
    /// </exception>
    public static (string NcbiWebEnvironment, string QueryKey) ParseESearchResponse(string eSearchResponseString)
    {
        ESearchResponse eSearchResponse = JsonSerializer.Deserialize<ESearchResponse>(eSearchResponseString, NcbiJsonOptions)
            ?? throw new ArgumentException($"Invalid eSearch response: {eSearchResponseString}");
        ESearchResult eSearchResult = eSearchResponse.ESearchResult;
        return (eSearchResult.NcbiWebEnvironment, eSearchResult.QueryKey);
    }

    /// <summary>
    /// Parses the eSummary response.
    /// </summary>
    /// <param name="eSummaryResponse">
    /// The eSummary response json.
    /// </param>
    /// <returns>
    /// List of <see cref="ESummaryResult"/>.
    /// </returns>
    public static List<ESummaryResult> ParseESummaryResponse(string eSummaryResponse)
    {
        using JsonDocument eSummaryDocument = JsonDocument.Parse(eSummaryResponse);
        if (eSummaryDocument.RootElement.TryGetProperty("result", out JsonElement eSummaryResult)
            && eSummaryResult.ValueKind == JsonValueKind.Object)
        {
            // filtering out "uids" array, and deserializing everything else as ESummaryResults
            return eSummaryResult.EnumerateObject()
                .Where(p => !p.NameEquals("uids"))
                .Select(p => p.Value.Deserialize<ESummaryResult>(NcbiJsonOptions)
                    ?? throw new JsonException($"Invalid eSummary response: {p.Value}"))
                .ToList();
        }

        return [];
    }

    /// <summary>
    /// Parses the ncbi ePost response.
    /// </summary>
    /// <param name="requestResult">
    /// The request result.
    /// </param>
    /// <returns>
    /// Tuple containing ncbi web environment and query key as <see cref="string"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown if EPost request result is invalid.
    /// </exception>
    public static (string NcbiWebEnvironment, string QueryKey) ParseEPostResponse(string requestResult)
    {
        XmlDocument document = new();
        document.LoadXml(requestResult);
        XmlNode? result = document.LastChild;
        (XmlElement? webEnv, XmlElement? queryKey) = (result?["WebEnv"], result?["QueryKey"]);

        if (webEnv?.FirstChild?.Value is null || queryKey?.FirstChild?.Value is null) throw new ArgumentException("EPost request result is invalid");

        return (webEnv.FirstChild.Value, queryKey.FirstChild.Value);
    }

    /// <summary>
    /// Gets the ids from ncbi search results.
    /// </summary>
    /// <param name="ncbiSearchResults">
    /// The ncbi search results.
    /// </param>
    /// <param name="includePartial">
    /// if set to <c>true</c> includes partial sequences.
    /// </param>
    /// <param name="minLength">
    /// The minimum sequence length to include in results.
    /// </param>
    /// <param name="maxLength">
    /// The maximum sequence length to include in results.
    /// </param>
    /// <returns>
    /// Sequences' accessions that passed filters.
    /// </returns>
    public static string[] GetIdsFromNcbiSearchResults(
        string ncbiSearchResults,
        bool includePartial,
        int minLength = 1,
        int maxLength = int.MaxValue)
    {
        string[] searchResults = Regex.Split(ncbiSearchResults, @"^\r\n", RegexOptions.Multiline);
        List<string> accessions = [];

        foreach (string block in searchResults)
        {
            if (!string.IsNullOrEmpty(block))
            {
                string[] blockLines = block.Split('\n');
                string sequenceName = blockLines[0];
                string sequenceLength = blockLines[1];
                string accession = blockLines[2];

                if (includePartial || !sequenceName.Contains("partial"))
                {
                    int length = GetLengthFromString(sequenceLength);
                    if (length >= minLength && length <= maxLength)
                    {
                        string[] idStrings = accession.Split(' ');
                        accessions.Add(idStrings[0]);
                    }
                }
            }
        }

        return accessions.ToArray();
    }

    /// <summary>
    /// Converts string formatted in en-US culture into integer.
    /// </summary>
    /// <param name="integer">
    ///  String containing integer in american format.
    /// </param>
    /// <returns>
    /// Integer value.
    /// </returns>
    /// <example>
    /// (string)"1,111,520" => (int)1111520
    /// </example>
    private static int GetLengthFromString(string integer)
    {
        integer = integer.Split(' ')[0];
        IFormatProvider provider = CultureInfo.CreateSpecificCulture("en-US");
        return int.Parse(integer, NumberStyles.Integer | NumberStyles.AllowThousands, provider);
    }
}
