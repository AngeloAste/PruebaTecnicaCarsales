namespace RickAndMortyBFF.Contracts.Dtos;

public class EpisodeListResponseDto
{
    public PageInfoDto Info { get; set; } = new();
    public List<EpisodeDto> Results { get; set; } = new();
}

public class PageInfoDto
{
    public int Count { get; set; }
    public int Pages { get; set; }
    public int? NextPage { get; set; }
    public int? PrevPage { get; set; }
}
