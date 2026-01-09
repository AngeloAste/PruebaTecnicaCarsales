using RickAndMortyBFF.DTOs;

namespace RickAndMortyBFF.Services;

/// <summary>
/// Servicio para interactuar con la API de Rick and Morty
/// </summary>
public interface IRickAndMortyService
{
    /// <summary>
    /// Obtiene una lista paginada de episodios
    /// </summary>
    /// <param name="page">Número de página</param>
    /// <param name="name">Filtro opcional por nombre</param>
    /// <returns>Respuesta paginada con episodios</returns>
    Task<PagedResponseDto<EpisodeDto>> GetEpisodesAsync(int page = 1, string? name = null);

    /// <summary>
    /// Obtiene un episodio específico por su ID
    /// </summary>
    /// <param name="id">ID del episodio</param>
    /// <returns>Episodio solicitado o null si no existe</returns>
    Task<EpisodeDto?> GetEpisodeByIdAsync(int id);
}
