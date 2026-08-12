using CineTrack.Application;
using Microsoft.AspNetCore.Mvc;

namespace CineTrack.Api.Controllers;

[ApiController]
[Route("api/recommendations")]
public class RecommendationsController : ControllerBase
{
    private readonly IRecommendationService _service;
    public RecommendationsController(IRecommendationService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string? genre, [FromQuery] int? minYear,
        [FromQuery] double? minRating, [FromQuery] int top = 5)
        => Ok(await _service.GetRecommendationsAsync(genre, minYear, minRating, top));
}
