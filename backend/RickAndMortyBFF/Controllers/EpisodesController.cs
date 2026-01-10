using Microsoft.AspNetCore.Mvc;
using RickAndMortyBFF.Contracts.Dtos;
using RickAndMortyBFF.Services;
using RickAndMortyBFF.Common.Errors;
using System.ComponentModel.DataAnnotations;

namespace RickAndMortyBFF.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EpisodesController : ControllerBase
{
    private readonly IEpisodesService _episodesService;

    public EpisodesController(IEpisodesService episodesService)
    {
        _episodesService = episodesService ?? throw new ArgumentNullException(nameof(episodesService));
    }

    [HttpGet]
    [ProducesResponseType(typeof(EpisodeListResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<EpisodeListResponseDto>> GetEpisodes(
        [FromQuery][Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0")] int page = 1,
        [FromQuery][MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")] string? name = null)
    {
        var result = await _episodesService.GetEpisodesAsync(page, name);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EpisodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<EpisodeDto>> GetEpisodeById(
        [Range(1, int.MaxValue, ErrorMessage = "Episode ID must be greater than 0")] int id)
    {
        var result = await _episodesService.GetEpisodeByIdAsync(id);

        if (result == null)
        {
            return NotFound(new ErrorResponse
            {
                Error = "Not Found",
                Message = $"Episode with ID {id} not found"
            });
        }

        return Ok(result);
    }
}
