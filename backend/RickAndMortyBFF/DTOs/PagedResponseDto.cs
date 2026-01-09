namespace RickAndMortyBFF.DTOs;

/// <summary>
/// DTO para respuestas paginadas
/// </summary>
/// <typeparam name="T">Tipo de datos en la respuesta</typeparam>
public class PagedResponseDto<T>
{
    public PageInfoDto Info { get; set; } = new();
    public List<T> Results { get; set; } = new();
}

/// <summary>
/// DTO para información de paginación
/// </summary>
public class PageInfoDto
{
    public int Count { get; set; }
    public int Pages { get; set; }
    public int? NextPage { get; set; }
    public int? PrevPage { get; set; }
}
