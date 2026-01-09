namespace RickAndMortyBFF.Models;

public class ApiResponse<T>
{
    public PageInfo Info { get; set; } = new();
    public List<T> Results { get; set; } = new();
}
