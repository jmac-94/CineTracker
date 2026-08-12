using CineTrack.Application;
using CineTrack.Application.Dtos;
using CineTrack.Domain;
using CineTrack.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineTrack.Api.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly CineTrackDbContext _db;
    private readonly IPosterStorage _posters;
    public MoviesController(CineTrackDbContext db, IPosterStorage posters)
    {
        _db = db;
        _posters = posters;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Movies.AsNoTracking().Include(m => m.Genre).OrderBy(m => m.Title);
        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(m => new MovieDto(m.Id, m.Title, m.Year, m.Genre!.Name, m.AverageRating, m.PosterUrl))
            .ToListAsync();

        return Ok(new PagedResult<MovieDto>(items, page, pageSize, total));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var movie = await _db.Movies.AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MovieDetailDto(
                m.Id, m.Title, m.Year, m.Genre!.Name, m.AverageRating, m.PosterUrl,
                m.Reviews
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new ReviewDto(r.Id, r.Rating, r.Comment, r.CreatedAt))
                    .ToList()))
            .FirstOrDefaultAsync();
        return movie is null ? NotFound() : Ok(movie);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateMovieDto dto)
    {
        var genreName = await _db.Genres.Where(g => g.Id == dto.GenreId).Select(g => g.Name).FirstOrDefaultAsync();
        if (genreName is null) return BadRequest($"El género {dto.GenreId} no existe.");

        var movie = new Movie { Title = dto.Title, Year = dto.Year, GenreId = dto.GenreId };
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();

        var result = new MovieDto(movie.Id, movie.Title, movie.Year, genreName, movie.AverageRating, movie.PosterUrl);
        return CreatedAtAction(nameof(Get), new { id = movie.Id }, result);
    }

    [HttpPost("{id:int}/poster")]
    [Authorize]
    public async Task<IActionResult> UploadPoster(int id, IFormFile file)
    {
        if (file is null || file.Length == 0) return BadRequest("Archivo vacío.");

        var movie = await _db.Movies.FirstOrDefaultAsync(m => m.Id == id);
        if (movie is null) return NotFound();

        await using var stream = file.OpenReadStream();
        movie.PosterUrl = await _posters.SaveAsync(id, stream, file.FileName);
        await _db.SaveChangesAsync();

        return Ok(new { movie.Id, movie.PosterUrl });
    }
}
