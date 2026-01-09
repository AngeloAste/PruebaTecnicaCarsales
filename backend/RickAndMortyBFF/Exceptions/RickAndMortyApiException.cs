namespace RickAndMortyBFF.Exceptions;

/*
 * BUENA PRÁCTICA: Custom Exceptions
 *
 * Las excepciones personalizadas permiten manejar errores específicos del dominio
 * de forma más precisa que las excepciones genéricas.
 *
 * Beneficios:
 * - Granularidad: Podemos capturar y manejar errores específicos de la API
 * - Contexto: Podemos agregar información adicional (StatusCode, RequestId, etc.)
 * - Debugging: Facilita identificar el origen del error en los logs
 * - Error Handling: Permite aplicar estrategias diferentes según el tipo de error
 * - Clean Code: Hace explícito qué tipo de errores puede lanzar cada método
 */

/// <summary>
/// Excepción personalizada para errores de la API de Rick and Morty
/// </summary>
public class RickAndMortyApiException : Exception
{
    public int? StatusCode { get; }

    public RickAndMortyApiException(string message) : base(message)
    {
    }

    public RickAndMortyApiException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public RickAndMortyApiException(string message, int statusCode)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public RickAndMortyApiException(string message, int statusCode, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}
