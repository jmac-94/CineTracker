using CineTrack.Application;

namespace CineTrack.Infrastructure;

public class FakeBlobPosterStorage : IPosterStorage
{
    private readonly ILogger<FakeBlobPosterStorage> _logger;

    public FakeBlobPosterStorage(ILogger<FakeBlobPosterStorage> logger) => _logger = logger;

    public async Task<string> SaveAsync(int movieId, Stream content, string fileName)
    {
        using var ms = new MemoryStream();
        await content.CopyToAsync(ms);

        var ext = Path.GetExtension(fileName);
        var blobName = $"posters/movie-{movieId}{ext}";
        _logger.LogInformation(
            "[FakeBlob] subiendo {Blob} ({Bytes} bytes) a Azure Blob Storage (simulado)", blobName, ms.Length);

        return $"https://fakeblob.local/{blobName}";
    }
}
