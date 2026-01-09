using RickAndMortyBFF.Constants;
using RickAndMortyBFF.Exceptions;
using System.Net;
using System.Text.Json;

namespace RickAndMortyBFF.Middleware;

/*
 * BUENA PRÁCTICA: Middleware de Manejo de Errores Centralizado
 *
 * El middleware intercepta TODAS las excepciones no manejadas en el pipeline HTTP
 * y las convierte en respuestas HTTP consistentes y bien formateadas.
 *
 * Beneficios:
 * - SINGLE RESPONSIBILITY: Todo el error handling en un solo lugar
 * - CONSISTENCY: Todas las respuestas de error tienen el mismo formato
 * - SEPARATION OF CONCERNS: Los controladores no necesitan try-catch masivos
 * - SECURITY: Evita exponer stack traces y detalles internos en producción
 * - LOGGING: Centraliza el logging de errores
 * - PATTERN MATCHING: Usa switch expressions de C# para código limpio
 *
 * Orden del Middleware Pipeline:
 * 1. Este middleware se registra temprano para capturar todos los errores
 * 2. Si ocurre una excepción en cualquier middleware posterior, la captura
 * 3. Convierte la excepción en una respuesta HTTP apropiada
 */

/// <summary>
/// Middleware para el manejo centralizado de errores
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, error, message) = exception switch
        {
            RickAndMortyApiException apiEx => (
                apiEx.StatusCode ?? (int)HttpStatusCode.InternalServerError,
                ApiConstants.ErrorMessages.InternalServerError,
                apiEx.Message
            ),
            ArgumentOutOfRangeException argEx => (
                (int)HttpStatusCode.BadRequest,
                "Parámetros inválidos",
                argEx.Message
            ),
            ArgumentNullException argNullEx => (
                (int)HttpStatusCode.BadRequest,
                "Parámetros requeridos faltantes",
                argNullEx.Message
            ),
            _ => (
                (int)HttpStatusCode.InternalServerError,
                ApiConstants.ErrorMessages.InternalServerError,
                "Ha ocurrido un error inesperado"
            )
        };

        context.Response.StatusCode = statusCode;

        var response = new
        {
            error,
            message,
            details = exception.InnerException?.Message
        };

        var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }
}
