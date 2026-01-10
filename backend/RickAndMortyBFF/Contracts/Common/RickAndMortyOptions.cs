namespace RickAndMortyBFF.Contracts.Common;

public class RickAndMortyOptions
{
    public const string SectionName = "RickAndMorty";

    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
    public int RetryCount { get; set; } = 3;
}
