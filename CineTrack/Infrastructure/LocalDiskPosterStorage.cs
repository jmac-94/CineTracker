using CineTrack.Application;

namespace CineTrack.Infrastructure;

public class LocalDiskPosterStorage : IPosterStorage
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<LocalDiskPosterStorage> _logger;

    public LocalDiskPosterStorage(IWebHostEnvironment env, ILogger<LocalDiskPosterStorage> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<string> SaveAsync(int movieId, Stream content, string fileName)
    {
        var ext = Path.GetExtension(fileName);
        var dir = Path.Combine(_env.ContentRootPath, "wwwroot", "posters");
        Directory.CreateDirectory(dir);

        var name = $"movie-{movieId}{ext}";
        var path = Path.Combine(dir, name);
        await using var fs = File.Create(path);
        await content.CopyToAsync(fs);

        _logger.LogInformation("[LocalDisk] poster guardado en {Path}", path);
        return $"/posters/{name}";
    }
}
