using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RoomixOS.Api.Converters;

/// <summary>
/// Custom JSON converter for TimeOnly that handles both 12-hour (AM/PM) and 24-hour formats
/// </summary>
public class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
{
    private const string TimeFormat12Hour = "h:mm tt";
    private const string TimeFormat24Hour = "HH:mm";
    private const string TimeFormat12HourWithSeconds = "h:mm:ss tt";
    private const string TimeFormat24HourWithSeconds = "HH:mm:ss";

    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Unexpected token type: {reader.TokenType}");
        }

        var timeString = reader.GetString();
        if (string.IsNullOrEmpty(timeString))
        {
            throw new JsonException("Time string cannot be null or empty");
        }

        // Try parsing 12-hour format with AM/PM first
        if (TimeOnly.TryParseExact(timeString, TimeFormat12Hour, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time12Hour))
        {
            return time12Hour;
        }

        // Try parsing 12-hour format with seconds
        if (TimeOnly.TryParseExact(timeString, TimeFormat12HourWithSeconds, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time12HourWithSeconds))
        {
            return time12HourWithSeconds;
        }

        // Try parsing 24-hour format
        if (TimeOnly.TryParseExact(timeString, TimeFormat24Hour, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time24Hour))
        {
            return time24Hour;
        }

        // Try parsing 24-hour format with seconds
        if (TimeOnly.TryParseExact(timeString, TimeFormat24HourWithSeconds, CultureInfo.InvariantCulture, DateTimeStyles.None, out var time24HourWithSeconds))
        {
            return time24HourWithSeconds;
        }

        // Try parsing with default culture
        if (TimeOnly.TryParse(timeString, out var defaultTime))
        {
            return defaultTime;
        }

        throw new JsonException($"Unable to parse time string '{timeString}'. Expected formats: 'h:mm tt', 'HH:mm', 'h:mm:ss tt', or 'HH:mm:ss'");
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
    {
        // Write as 12-hour format with AM/PM for consistency with frontend
        writer.WriteStringValue(value.ToString(TimeFormat12Hour, CultureInfo.InvariantCulture));
    }
}
