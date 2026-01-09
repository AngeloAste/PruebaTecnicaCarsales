namespace RickAndMortyBFF.Configuration;

/*
 * BUENA PRÁCTICA: Options Pattern
 *
 * El Options Pattern es un patrón recomendado por Microsoft para manejar configuraciones
 * de forma fuertemente tipada en lugar de usar strings mágicos.
 *
 * Beneficios:
 * - Type safety: Errores de configuración detectados en tiempo de compilación
 * - IntelliSense: Autocompletado al usar las opciones
 * - Validación: Permite validar la configuración al inicio de la aplicación
 * - Testability: Fácil de mockear en pruebas unitarias
 * - Single Responsibility: Separa la configuración de la lógica de negocio
 */

/// <summary>
/// Opciones de configuración para la API de Rick and Morty
/// </summary>
public class RickAndMortyApiOptions
{
    public const string SectionName = "RickAndMortyApi";

    /// <summary>
    /// URL base de la API de Rick and Morty
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Timeout en segundos para las peticiones HTTP
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Número de reintentos en caso de fallo
    /// </summary>
    public int RetryCount { get; set; } = 3;
}
