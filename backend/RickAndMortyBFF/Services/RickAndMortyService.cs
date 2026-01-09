using Microsoft.Extensions.Options;
using RickAndMortyBFF.Configuration;
using RickAndMortyBFF.Constants;
using RickAndMortyBFF.DTOs;
using RickAndMortyBFF.Exceptions;
using RickAndMortyBFF.Mappers;
using RickAndMortyBFF.Models;
using System.Text.Json;

namespace RickAndMortyBFF.Services;

/*
 * BUENAS PRÁCTICAS APLICADAS EN ESTE SERVICIO:
 *
 * 1. DEPENDENCY INJECTION (DI):
 *    - Todas las dependencias se inyectan por constructor
 *    - Permite testing con mocks y facilita el desacoplamiento
 *
 * 2. INTERFACE SEGREGATION (SOLID - I):
 *    - IRickAndMortyService define el contrato
 *    - Permite cambiar la implementación sin afectar consumidores
 *
 * 3. GUARD CLAUSES / DEFENSIVE PROGRAMMING:
 *    - Null checks en el constructor (?? throw new ArgumentNullException)
 *    - Validación de parámetros antes de usarlos (ValidatePage, ValidateId)
 *
 * 4. SEPARATION OF CONCERNS:
 *    - Métodos privados para lógica auxiliar (BuildUrl, Deserialize, Validate)
 *    - Cada método tiene una responsabilidad única
 *
 * 5. STRUCTURED LOGGING:
 *    - LogInformation para flujo normal
 *    - LogWarning para situaciones anómalas pero manejables
 *    - LogError para errores inesperados
 *    - Uso de placeholders {Parameter} en lugar de concatenación
 *
 * 6. ERROR HANDLING:
 *    - Try-catch específicos por tipo de error
 *    - Conversión a excepciones de dominio (RickAndMortyApiException)
 *    - Preservación del InnerException para debugging
 */

/// <summary>
/// Implementación del servicio para interactuar con la API de Rick and Morty
/// </summary>
public class RickAndMortyService : IRickAndMortyService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RickAndMortyService> _logger;
    private readonly RickAndMortyApiOptions _apiOptions;
    private readonly JsonSerializerOptions _jsonOptions;

    public RickAndMortyService(
        HttpClient httpClient,
        ILogger<RickAndMortyService> logger,
        IOptions<RickAndMortyApiOptions> apiOptions)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _apiOptions = apiOptions?.Value ?? throw new ArgumentNullException(nameof(apiOptions));

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    /// <inheritdoc />
    public async Task<PagedResponseDto<EpisodeDto>> GetEpisodesAsync(int page = 1, string? name = null)
    {
        ValidatePage(page);

        try
        {
            var url = BuildEpisodesUrl(page, name);
            var fullUrl = new Uri(_httpClient.BaseAddress!, url);
            _logger.LogInformation("Obteniendo episodios - URL: {Url}, Página: {Page}, Nombre: {Name}",
                fullUrl, page, name ?? "N/A");

            var response = await _httpClient.GetAsync(url);

            // Si la página no existe (404), devolver respuesta vacía en lugar de error
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Página {Page} no encontrada, devolviendo respuesta vacía", page);
                return new PagedResponseDto<EpisodeDto>
                {
                    Info = new PageInfoDto
                    {
                        Count = 0,
                        Pages = 0,
                        NextPage = null,
                        PrevPage = page > 1 ? page - 1 : null
                    },
                    Results = new List<EpisodeDto>()
                };
            }

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var apiResponse = DeserializeResponse<ApiResponse<Episode>>(content);

            var result = apiResponse.ToPagedDto();
            _logger.LogInformation("Episodios obtenidos exitosamente - Total: {Count}", result.Results.Count);

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error HTTP al obtener episodios. StatusCode: {StatusCode}, Message: {Message}",
                ex.StatusCode, ex.Message);
            throw new RickAndMortyApiException(
                $"{ApiConstants.ErrorMessages.ApiConnectionError}: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error al deserializar respuesta de episodios");
            throw new RickAndMortyApiException(ApiConstants.ErrorMessages.DataProcessingError, ex);
        }
    }

    /// <inheritdoc />
    public async Task<EpisodeDto?> GetEpisodeByIdAsync(int id)
    {
        ValidateId(id);

        try
        {
            _logger.LogInformation("Obteniendo episodio con ID: {EpisodeId}", id);

            var response = await _httpClient.GetAsync($"{ApiConstants.Endpoints.Episodes}/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Episodio {EpisodeId} no encontrado", id);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var episode = DeserializeResponse<Episode>(content);

            var result = episode.ToDto();
            _logger.LogInformation("Episodio {EpisodeId} obtenido exitosamente", id);

            return result;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error HTTP al obtener episodio {EpisodeId}", id);
            throw new RickAndMortyApiException(
                $"{ApiConstants.ErrorMessages.ApiConnectionError} - ID: {id}", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error al deserializar episodio {EpisodeId}", id);
            throw new RickAndMortyApiException(
                $"{ApiConstants.ErrorMessages.DataProcessingError} - ID: {id}", ex);
        }
    }

    #region Private Methods

    /// <summary>
    /// Construye la URL para obtener episodios con parámetros opcionales
    /// </summary>
    private static string BuildEpisodesUrl(int page, string? name)
    {
        var url = $"{ApiConstants.Endpoints.Episodes}?{ApiConstants.QueryParameters.Page}={page}";

        if (!string.IsNullOrWhiteSpace(name))
        {
            url += $"&{ApiConstants.QueryParameters.Name}={Uri.EscapeDataString(name)}";
        }

        return url;
    }

    /// <summary>
    /// Deserializa una respuesta JSON a un tipo específico
    /// </summary>
    private T DeserializeResponse<T>(string content)
    {
        var result = JsonSerializer.Deserialize<T>(content, _jsonOptions);

        if (result == null)
        {
            throw new JsonException("La respuesta de la API es nula o inválida");
        }

        return result;
    }

    /// <summary>
    /// Valida que el número de página sea válido
    /// </summary>
    private static void ValidatePage(int page)
    {
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "El número de página debe ser mayor a 0");
        }
    }

    /// <summary>
    /// Valida que el ID sea válido
    /// </summary>
    private static void ValidateId(int id)
    {
        if (id < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "El ID debe ser mayor a 0");
        }
    }

    #endregion
}
