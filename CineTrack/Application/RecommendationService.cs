using CineTrack.Application.Dtos;
using CineTrack.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CineTrack.Application;

public class RecommendationService : IRecommendationService
{
    private readonly CineTrackDbContext _db;
    public RecommendationService(CineTrackDbContext db) => _db = db;

    public async Task<List<MovieDto>> GetRecommendationsAsync(
        string? genre, int? minYear, double? minRating, int top)
    {
        var query = _db.Movies.AsNoTracking().Include(m => m.Genre).AsQueryable();

        if (!string.IsNullOrWhiteSpace(genre)) query = query.Where(m => m.Genre!.Name == genre);
        if (minYear is not null)               query = query.Where(m => m.Year >= minYear);
        if (minRating is not null)             query = query.Where(m => m.AverageRating >= minRating);

        return await query
            .OrderByDescending(m => m.AverageRating)
            .Take(Math.Clamp(top, 1, 50))
            .Select(m => new MovieDto(m.Id, m.Title, m.Year, m.Genre!.Name, m.AverageRating, m.PosterUrl))
            .ToListAsync();
    }
}
