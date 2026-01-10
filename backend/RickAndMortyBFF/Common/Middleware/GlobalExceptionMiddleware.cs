using System.Net;
using System.Text.Json;
using RickAndMortyBFF.Common.Errors;

namespace RickAndMortyBFF.Common.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, error, message) = MapException(exception);

        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Server error: {Message}", exception.Message);
        }
        else if (statusCode >= 400)
        {
            _logger.LogWarning(exception, "Client error: {Message}", exception.Message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var errorResponse = new ErrorResponse
        {
            Error = error,
            Message = message,
            Details = context.Request.HttpContext.RequestServices
                .GetRequiredService<IHostEnvironment>().IsDevelopment()
                ? exception.InnerException?.Message
                : null
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }

    private static (int StatusCode, string Error, string Message) MapException(Exception exception)
    {
        return exception switch
        {
            ExternalApiException externalEx => (
                (int)HttpStatusCode.BadGateway,
                "Bad Gateway",
                $"External API ({externalEx.ApiName}) error: {externalEx.Message}"
            ),

            ApiException apiEx => (
                apiEx.StatusCode,
                GetErrorNameFromStatusCode(apiEx.StatusCode),
                apiEx.Message
            ),

            ArgumentException or ArgumentNullException or ArgumentOutOfRangeException => (
                (int)HttpStatusCode.BadRequest,
                "Bad Request",
                exception.Message
            ),

            _ => (
                (int)HttpStatusCode.InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred"
            )
        };
    }

    private static string GetErrorNameFromStatusCode(int statusCode)
    {
        return statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            409 => "Conflict",
            422 => "Unprocessable Entity",
            500 => "Internal Server Error",
            502 => "Bad Gateway",
            503 => "Service Unavailable",
            _ => "Error"
        };
    }
}
