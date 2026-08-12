using CineTrack.Application.Dtos;
using CineTrack.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineTrack.Api.Controllers;

[ApiController]
[Route("api/genres")]
public class GenresController : ControllerBase
{
    private readonly CineTrackDbContext _db;
    public GenresController(CineTrackDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Genres
        .AsNoTracking()
        .Select(g => new GenreDto(g.Id, g.Name))
        .ToListAsync());
}
