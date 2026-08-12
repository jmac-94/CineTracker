using CineTrack.Application;
using Microsoft.EntityFrameworkCore;

namespace CineTrack.Infrastructure;

public class RatingWorker : BackgroundService
{
    private readonly IRatingQueue _queue;
    private readonly IServiceProvider _services;
    private readonly ILogger<RatingWorker> _logger;

    public RatingWorker(IRatingQueue queue, IServiceProvider services, ILogger<RatingWorker> logger)
    {
        _queue = queue;
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var movieId in _queue.ReadAllAsync(stoppingToken))
        {
            _logger.LogInformation("[Function] recomputando rating de movie {MovieId}", movieId);

            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CineTrackDbContext>();

            var movie = await db.Movies.Include(m => m.Reviews)
                .FirstOrDefaultAsync(m => m.Id == movieId, stoppingToken);
            if (movie is null) continue;

            movie.AverageRating = movie.Reviews.Count == 0
                ? 0
                : Math.Round(movie.Reviews.Average(r => r.Rating), 2);
            await db.SaveChangesAsync(stoppingToken);
        }
    }
}
