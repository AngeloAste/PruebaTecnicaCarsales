using RickAndMortyBFF.Contracts.External;

namespace RickAndMortyBFF.Clients;

public interface IRickAndMortyClient
{
    Task<RickAndMortyApiResponse<RickAndMortyEpisode>> GetEpisodesAsync(int page, string? name = null);
    Task<RickAndMortyEpisode?> GetEpisodeByIdAsync(int id);
}
