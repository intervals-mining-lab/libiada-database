namespace Libiada.Database.Models.NcbiSequencesData;

using System.Text.Json.Serialization;

public record ESummaryResult
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonConverter(typeof(DateOnlyJsonConverter))]
    [JsonPropertyName("updatedate")]
    public required DateOnly UpdateDate { get; init; }

    [JsonPropertyName("accessionversion")]
    public required string AccessionVersion { get; init; }

    [JsonPropertyName("completeness")]
    public string? Completeness { get; init; }

    [JsonPropertyName("organism")]
    public required string Organism { get; init; }
}