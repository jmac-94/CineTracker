namespace CineTrack.Application;

public interface IRatingQueue
{
    ValueTask EnqueueAsync(int movieId);
    IAsyncEnumerable<int> ReadAllAsync(CancellationToken ct);
}
