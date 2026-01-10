using RickAndMortyBFF.Contracts.Dtos;
using RickAndMortyBFF.Common.Errors;
using RickAndMortyBFF.Clients;
using RickAndMortyBFF.Contracts.External;

namespace RickAndMortyBFF.Services;

public class EpisodesService : IEpisodesService
{
    private readonly IRickAndMortyClient _client;
    private readonly ILogger<EpisodesService> _logger;

    public EpisodesService(IRickAndMortyClient client, ILogger<EpisodesService> logger)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<EpisodeListResponseDto> GetEpisodesAsync(int page, string? name = null)
    {
        if (page < 1)
        {
            throw new ApiException(400, "Page number must be greater than 0");
        }

        _logger.LogInformation("Getting episodes - Page: {Page}, Name: {Name}", page, name ?? "N/A");

        var externalResponse = await _client.GetEpisodesAsync(page, name);

        var response = new EpisodeListResponseDto
        {
            Info = new PageInfoDto
            {
                Count = externalResponse.Info.Count,
                Pages = externalResponse.Info.Pages,
                NextPage = ExtractPageNumber(externalResponse.Info.Next),
                PrevPage = ExtractPageNumber(externalResponse.Info.Prev)
            },
            Results = externalResponse.Results.Select(MapToDto).ToList()
        };

        _logger.LogInformation("Episodes retrieved successfully - Count: {Count}", response.Results.Count);

        return response;
    }

    public async Task<EpisodeDto?> GetEpisodeByIdAsync(int id)
    {
        if (id < 1)
        {
            throw new ApiException(400, "Episode ID must be greater than 0");
        }

        _logger.LogInformation("Getting episode by ID: {EpisodeId}", id);

        var externalEpisode = await _client.GetEpisodeByIdAsync(id);

        if (externalEpisode == null)
        {
            _logger.LogWarning("Episode {EpisodeId} not found", id);
            return null;
        }

        var dto = MapToDto(externalEpisode);

        _logger.LogInformation("Episode {EpisodeId} retrieved successfully", id);

        return dto;
    }

    private static EpisodeDto MapToDto(RickAndMortyEpisode external)
    {
        return new EpisodeDto
        {
            Id = external.Id,
            Name = external.Name,
            AirDate = external.AirDate,
            EpisodeCode = external.EpisodeCode,
            CharacterCount = external.Characters?.Count ?? 0,
            Url = external.Url,
            Created = external.Created
        };
    }

    private static int? ExtractPageNumber(string? url)
    {
        if (string.IsNullOrEmpty(url))
            return null;

        try
        {
            var uri = new Uri(url);
            var queryParams = uri.Query.TrimStart('?').Split('&');

            foreach (var param in queryParams)
            {
                var parts = param.Split('=');
                if (parts.Length == 2 && parts[0] == "page")
                {
                    return int.TryParse(parts[1], out var page) ? page : null;
                }
            }
        }
        catch
        {
        }

        return null;
    }
}
