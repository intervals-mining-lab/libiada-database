namespace Libiada.Database.Models.NcbiSequencesData;

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Date parser for json files that use nonstandard date format (not ISO 8601-1:2019).
/// </summary>
public sealed class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string value = reader.GetString() ?? throw new JsonException("Date shouldn't be null if property is present.");
        if (DateOnly.TryParse(value, CultureInfo.InvariantCulture, out DateOnly date))
        {
            return date;
        }

        throw new JsonException($"Invalid date: {value}");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString(CultureInfo.InvariantCulture));
}
