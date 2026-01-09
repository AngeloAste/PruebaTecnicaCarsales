using Microsoft.AspNetCore.Mvc;
using RickAndMortyBFF.Constants;
using RickAndMortyBFF.DTOs;
using RickAndMortyBFF.Exceptions;
using RickAndMortyBFF.Services;
using System.ComponentModel.DataAnnotations;

namespace RickAndMortyBFF.Controllers;

/*
 * BUENAS PRÁCTICAS APLICADAS EN ESTE CONTROLADOR:
 *
 * 1. DATA ANNOTATIONS / VALIDATION:
 *    - [Range], [MaxLength] para validar parámetros automáticamente
 *    - ASP.NET Core valida antes de ejecutar el método
 *    - Reduce código boilerplate de validación manual
 *
 * 2. API DOCUMENTATION (OpenAPI/Swagger):
 *    - XML comments (///) para documentar métodos
 *    - [ProducesResponseType] para documentar posibles respuestas
 *    - Tipos genéricos (typeof) para que Swagger genere schemas correctos
 *
 * 3. HTTP STATUS CODES:
 *    - 200 OK: Operación exitosa
 *    - 400 Bad Request: Parámetros inválidos
 *    - 404 Not Found: Recurso no encontrado
 *    - 500 Internal Server Error: Error del servidor
 *
 * 4. CONSISTENT ERROR RESPONSES:
 *    - Todas las respuestas de error usan ErrorResponse
 *    - Mismo formato en toda la API
 *
 * 5. EXCEPTION HANDLING POR CAPAS:
 *    - Captura ArgumentOutOfRangeException (validación)
 *    - Captura RickAndMortyApiException (errores de dominio)
 *    - Captura Exception genérica como último recurso
 *    - Logging diferenciado por tipo de error (Warning vs Error)
 *
 * 6. DEPENDENCY INJECTION:
 *    - Inyección del servicio (IRickAndMortyService)
 *    - Inyección del logger
 *    - Null checks en constructor
 */

/// <summary>
/// Controlador para gestionar episodios de Rick and Morty
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EpisodesController : ControllerBase
{
    private readonly IRickAndMortyService _rickAndMortyService;
    private readonly ILogger<EpisodesController> _logger;

    public EpisodesController(
        IRickAndMortyService rickAndMortyService,
        ILogger<EpisodesController> logger)
    {
        _rickAndMortyService = rickAndMortyService ?? throw new ArgumentNullException(nameof(rickAndMortyService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Obtiene una lista paginada de episodios
    /// </summary>
    /// <param name="page">Número de página (por defecto 1, mínimo 1)</param>
    /// <param name="name">Filtro por nombre del episodio (opcional)</param>
    /// <returns>Lista paginada de episodios</returns>
    /// <remarks>
    /// Si la página solicitada no existe o está fuera de rango,
    /// se devuelve un resultado vacío (200 OK) con count=0 y results=[].
    /// </remarks>
    /// <response code="200">Lista de episodios obtenida exitosamente (puede estar vacía si la página no existe)</response>
    /// <response code="400">Parámetros de entrada inválidos</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponseDto<EpisodeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResponseDto<EpisodeDto>>> GetEpisodes(
        [FromQuery][Range(1, int.MaxValue)] int page = 1,
        [FromQuery][MaxLength(100)] string? name = null)
    {
        try
        {
            var result = await _rickAndMortyService.GetEpisodesAsync(page, name);
            return Ok(result);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _logger.LogWarning(ex, "Parámetros inválidos - Página: {Page}", page);
            return BadRequest(new ErrorResponse
            {
                Error = "Parámetros inválidos",
                Message = ex.Message
            });
        }
        catch (RickAndMortyApiException ex)
        {
            _logger.LogError(ex, "Error al obtener episodios");
            return StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse
            {
                Error = ApiConstants.ErrorMessages.InternalServerError,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al obtener episodios");
            return StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse
            {
                Error = ApiConstants.ErrorMessages.InternalServerError,
                Message = "Ha ocurrido un error inesperado"
            });
        }
    }

    /// <summary>
    /// Obtiene un episodio específico por su ID
    /// </summary>
    /// <param name="id">ID del episodio (mínimo 1)</param>
    /// <returns>Episodio solicitado</returns>
    /// <response code="200">Episodio obtenido exitosamente</response>
    /// <response code="400">ID inválido</response>
    /// <response code="404">Episodio no encontrado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EpisodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EpisodeDto>> GetEpisodeById([Range(1, int.MaxValue)] int id)
    {
        try
        {
            var result = await _rickAndMortyService.GetEpisodeByIdAsync(id);

            if (result == null)
            {
                _logger.LogWarning("Episodio {EpisodeId} no encontrado", id);
                return NotFound(new ErrorResponse
                {
                    Error = ApiConstants.ErrorMessages.EpisodeNotFound,
                    Message = $"No se encontró el episodio con ID {id}"
                });
            }

            return Ok(result);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _logger.LogWarning(ex, "ID inválido: {EpisodeId}", id);
            return BadRequest(new ErrorResponse
            {
                Error = "ID inválido",
                Message = ex.Message
            });
        }
        catch (RickAndMortyApiException ex)
        {
            _logger.LogError(ex, "Error al obtener episodio {EpisodeId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse
            {
                Error = ApiConstants.ErrorMessages.InternalServerError,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al obtener episodio {EpisodeId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse
            {
                Error = ApiConstants.ErrorMessages.InternalServerError,
                Message = "Ha ocurrido un error inesperado"
            });
        }
    }
}

/// <summary>
/// Modelo de respuesta para errores
/// </summary>
public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
}
