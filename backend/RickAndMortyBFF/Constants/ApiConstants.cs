namespace RickAndMortyBFF.Constants;

/*
 * BUENA PRÁCTICA: Eliminar Magic Strings y Magic Numbers
 *
 * Los "magic strings/numbers" son valores literales dispersos en el código que
 * dificultan el mantenimiento. Centralizarlos en constantes mejora la calidad.
 *
 * Beneficios:
 * - Maintainability: Cambiar un valor en un solo lugar en vez de buscar en todo el código
 * - Consistency: Garantiza que se use el mismo valor en toda la aplicación
 * - Refactoring: IntelliSense ayuda a encontrar todos los usos de una constante
 * - Type Safety: Reduce errores de tipeo en strings
 * - Documentation: Las constantes agrupadas sirven como documentación
 */

/// <summary>
/// Constantes utilizadas en la aplicación
/// </summary>
public static class ApiConstants
{
    /// <summary>
    /// Nombre de la política de CORS
    /// </summary>
    public const string CorsPolicyName = "AllowAngularApp";

    /// <summary>
    /// Endpoints de la API de Rick and Morty
    /// </summary>
    public static class Endpoints
    {
        public const string Episodes = "episode";
        public const string Characters = "character";
        public const string Locations = "location";
    }

    /// <summary>
    /// Mensajes de error
    /// </summary>
    public static class ErrorMessages
    {
        public const string ApiConnectionError = "Error al conectar con la API de Rick and Morty";
        public const string DataProcessingError = "Error al procesar los datos de la API";
        public const string EpisodeNotFound = "Episodio no encontrado";
        public const string InternalServerError = "Error interno del servidor";
    }

    /// <summary>
    /// Parámetros de consulta
    /// </summary>
    public static class QueryParameters
    {
        public const string Page = "page";
        public const string Name = "name";
    }
}
