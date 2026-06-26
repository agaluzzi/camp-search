using System.Drawing;
using System.Text.Json.Serialization;

namespace CampSearch;

public record CalendarEvent
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("url")]
    public required string Url { get; init; }

    [JsonPropertyName("start")]
    public string Start { get; }

    [JsonPropertyName("end")]
    public string End { get; }

    [JsonPropertyName("backgroundColor")]
    public string BackgroundColor { get; init; }

    [JsonPropertyName("borderColor")]
    public string BorderColor { get; init; }

    [JsonPropertyName("textColor")]
    public string TextColor { get; init; }

    [JsonPropertyName("extendedProps")]
    public EventAttributes Attributes { get; init; }

    public CalendarEvent(DateOnly start, DateOnly end)
    {
        Start = start.ToString("O");
        End = end.AddDays(1).ToString("O"); // because end day is exclusive
    }
}

public record EventAttributes
{
    // TODO?
}