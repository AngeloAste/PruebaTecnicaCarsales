using RickAndMortyBFF.DTOs;
using RickAndMortyBFF.Models;

namespace RickAndMortyBFF.Mappers;

/*
 * BUENA PRÁCTICA: Mapper Pattern con Extension Methods
 *
 * Los mappers centralizan la lógica de conversión entre objetos de diferentes capas.
 * Usar extension methods (this) hace el código más limpio y fluido.
 *
 * Beneficios:
 * - Single Responsibility: Toda la lógica de mapeo está en un solo lugar
 * - DRY: No repetimos la lógica de conversión en múltiples lugares
 * - Testability: Fácil de probar de forma aislada
 * - Maintainability: Si cambia el mapeo, solo actualizamos un archivo
 * - Fluent API: episode.ToDto() es más legible que Mapper.Map(episode)
 */

/// <summary>
/// Mapper para convertir entre modelos de Episode y DTOs
/// </summary>
public static class EpisodeMapper
{
    /// <summary>
    /// Convierte un Episode a EpisodeDto
    /// </summary>
    public static EpisodeDto ToDto(this Episode episode)
    {
        return new EpisodeDto
        {
            Id = episode.Id,
            Name = episode.Name,
            AirDate = episode.AirDate,
            EpisodeCode = episode.EpisodeCode,
            CharacterCount = episode.Characters?.Count ?? 0,
            Url = episode.Url,
            Created = episode.Created
        };
    }

    /// <summary>
    /// Convierte una ApiResponse a PagedResponseDto
    /// </summary>
    public static PagedResponseDto<EpisodeDto> ToPagedDto(this ApiResponse<Episode> apiResponse)
    {
        return new PagedResponseDto<EpisodeDto>
        {
            Info = new PageInfoDto
            {
                Count = apiResponse.Info.Count,
                Pages = apiResponse.Info.Pages,
                NextPage = ExtractPageNumber(apiResponse.Info.Next),
                PrevPage = ExtractPageNumber(apiResponse.Info.Prev)
            },
            Results = apiResponse.Results.Select(e => e.ToDto()).ToList()
        };
    }

    /// <summary>
    /// Extrae el número de página de una URL
    /// </summary>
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
            // Si hay error al parsear la URL, retornar null
        }

        return null;
    }
}
