using CineTrack.Application;
using CineTrack.Application.Dtos;
using CineTrack.Domain;
using CineTrack.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineTrack.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly CineTrackDbContext _db;
    private readonly IRatingQueue _queue;
    public ReviewsController(CineTrackDbContext db, IRatingQueue queue)
    {
        _db = db;
        _queue = queue;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateReviewDto dto)
    {
        if (!await _db.Movies.AnyAsync(m => m.Id == dto.MovieId))
            return NotFound($"La película {dto.MovieId} no existe.");

        _db.Reviews.Add(new Review { MovieId = dto.MovieId, Rating = dto.Rating, Comment = dto.Comment });
        await _db.SaveChangesAsync();

        await _queue.EnqueueAsync(dto.MovieId);
        return Accepted();
    }
}
