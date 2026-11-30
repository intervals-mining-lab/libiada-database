namespace Libiada.Database.Models.NcbiSequencesData;

using System.Text.Json.Serialization;

public record class ESearchResult
{
    [JsonPropertyName("webenv")]
    public required string NcbiWebEnvironment { get; init; }

    [JsonPropertyName("querykey")]
    public required string QueryKey { get; init; }

    [JsonPropertyName("count")]
    public required int Count { get; init; }
}
