using RickAndMortyBFF.Contracts.Dtos;

namespace RickAndMortyBFF.Services;

public interface IEpisodesService
{
    Task<EpisodeListResponseDto> GetEpisodesAsync(int page, string? name = null);
    Task<EpisodeDto?> GetEpisodeByIdAsync(int id);
}
