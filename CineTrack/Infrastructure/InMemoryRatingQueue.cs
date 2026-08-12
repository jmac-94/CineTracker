using System.Threading.Channels;
using CineTrack.Application;

namespace CineTrack.Infrastructure;

public class InMemoryRatingQueue : IRatingQueue
{
    private readonly Channel<int> _channel = Channel.CreateUnbounded<int>();

    public ValueTask EnqueueAsync(int movieId) => _channel.Writer.WriteAsync(movieId);

    public IAsyncEnumerable<int> ReadAllAsync(CancellationToken ct) => _channel.Reader.ReadAllAsync(ct);
}
