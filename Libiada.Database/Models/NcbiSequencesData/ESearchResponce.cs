namespace Libiada.Database.Models.NcbiSequencesData;

using System.Text.Json.Serialization;

public record class ESearchResponse
{
    [JsonPropertyName("esearchresult")]
    public required ESearchResult ESearchResult { get; init; }
}
