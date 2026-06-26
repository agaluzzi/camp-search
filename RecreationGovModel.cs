using System.Text.Json.Serialization;

namespace CampSearch;

public record CampgroundAvailability
{
    [JsonPropertyName("campsites")]
    public Dictionary<string, Campsite> Campsites { get; init; }
}

public record Campsite
{
    [JsonPropertyName("campsite_id")]
    public string Id { get; init; }

    [JsonPropertyName("campsite_type")]
    public string Type { get; init; }

    [JsonPropertyName("site")]
    public string Site { get; init; }

    [JsonPropertyName("loop")]
    public string Loop { get; init; }

    [JsonPropertyName("capacity_rating")]
    public string Capacity { get; init; }

    [JsonPropertyName("availabilities")]
    public Dictionary<DateTime, string> Availabilities { get; init; }
}