using System.Text.Json.Serialization;

namespace RickAndMortyBFF.Contracts.External;

public class RickAndMortyApiResponse<T>
{
    public RickAndMortyPageInfo Info { get; set; } = new();
    public List<T> Results { get; set; } = new();
}

public class RickAndMortyPageInfo
{
    public int Count { get; set; }
    public int Pages { get; set; }
    public string? Next { get; set; }
    public string? Prev { get; set; }
}

public class RickAndMortyEpisode
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("air_date")]
    public string AirDate { get; set; } = string.Empty;

    [JsonPropertyName("episode")]
    public string EpisodeCode { get; set; } = string.Empty;

    public List<string> Characters { get; set; } = new();
    public string Url { get; set; } = string.Empty;
    public DateTime Created { get; set; }
}
