namespace RickAndMortyBFF.Configuration;

/// <summary>
/// Opciones de configuración para CORS
/// </summary>
public class CorsOptions
{
    public const string SectionName = "Cors";

    /// <summary>
    /// Orígenes permitidos para CORS
    /// </summary>
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
}
