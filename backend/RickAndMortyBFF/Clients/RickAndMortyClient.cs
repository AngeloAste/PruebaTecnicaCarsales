using System.Net;
using System.Text.Json;
using RickAndMortyBFF.Common.Errors;
using RickAndMortyBFF.Contracts.External;

namespace RickAndMortyBFF.Clients;

public class RickAndMortyClient : IRickAndMortyClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RickAndMortyClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;
    private const string ApiName = "RickAndMortyAPI";

    public RickAndMortyClient(HttpClient httpClient, ILogger<RickAndMortyClient> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<RickAndMortyApiResponse<RickAndMortyEpisode>> GetEpisodesAsync(int page, string? name = null)
    {
        var url = BuildEpisodesUrl(page, name);

        try
        {
            _logger.LogInformation("Calling external API: {Url}", url);

            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning("External API returned 404 for page {Page}", page);
                return new RickAndMortyApiResponse<RickAndMortyEpisode>
                {
                    Info = new RickAndMortyPageInfo { Count = 0, Pages = 0 },
                    Results = new List<RickAndMortyEpisode>()
                };
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("External API error: {StatusCode} - {Content}",
                    response.StatusCode, errorContent);

                throw new ExternalApiException(
                    ApiName,
                    $"External API returned {response.StatusCode}",
                    (int)response.StatusCode);
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<RickAndMortyApiResponse<RickAndMortyEpisode>>(content, _jsonOptions);

            if (result == null)
            {
                throw new ExternalApiException(ApiName, "Failed to deserialize external API response");
            }

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request failed when calling external API");
            throw new ExternalApiException(ApiName, "Network error calling external API", ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout calling external API");
            throw new ExternalApiException(ApiName, "Timeout calling external API", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse external API response");
            throw new ExternalApiException(ApiName, "Invalid response from external API", ex);
        }
        catch (ExternalApiException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling external API");
            throw new ExternalApiException(ApiName, "Unexpected error calling external API", ex);
        }
    }

    public async Task<RickAndMortyEpisode?> GetEpisodeByIdAsync(int id)
    {
        var url = $"episode/{id}";

        try
        {
            _logger.LogInformation("Calling external API: {Url}", url);

            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning("External API returned 404 for episode {EpisodeId}", id);
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("External API error: {StatusCode} - {Content}",
                    response.StatusCode, errorContent);

                throw new ExternalApiException(
                    ApiName,
                    $"External API returned {response.StatusCode}",
                    (int)response.StatusCode);
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<RickAndMortyEpisode>(content, _jsonOptions);

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request failed when calling external API");
            throw new ExternalApiException(ApiName, "Network error calling external API", ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout calling external API");
            throw new ExternalApiException(ApiName, "Timeout calling external API", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse external API response");
            throw new ExternalApiException(ApiName, "Invalid response from external API", ex);
        }
        catch (ExternalApiException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling external API");
            throw new ExternalApiException(ApiName, "Unexpected error calling external API", ex);
        }
    }

    private static string BuildEpisodesUrl(int page, string? name)
    {
        var url = $"episode?page={page}";

        if (!string.IsNullOrWhiteSpace(name))
        {
            url += $"&name={Uri.EscapeDataString(name)}";
        }

        return url;
    }
}
