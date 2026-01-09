namespace RickAndMortyBFF.DTOs;

/*
 * BUENA PRÁCTICA: Data Transfer Objects (DTO)
 *
 * Los DTOs son objetos que transportan datos entre capas de la aplicación.
 * Separan el modelo de la API externa del modelo que exponemos a los clientes.
 *
 * Beneficios:
 * - Separation of Concerns: El modelo interno no está acoplado a la API externa
 * - Seguridad: Solo exponemos la información necesaria, ocultamos datos sensibles
 * - Versionado: Podemos cambiar el modelo interno sin afectar el contrato de la API
 * - Optimización: Podemos transformar/agregar datos (ej: CharacterCount en lugar de lista completa)
 * - Clean Architecture: Respeta las capas de la arquitectura
 */

/// <summary>
/// DTO para la respuesta de episodio
/// </summary>
public class EpisodeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AirDate { get; set; } = string.Empty;
    public string EpisodeCode { get; set; } = string.Empty;
    public int CharacterCount { get; set; }
    public string Url { get; set; } = string.Empty;
    public DateTime Created { get; set; }
}
