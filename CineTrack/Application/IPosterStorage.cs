namespace CineTrack.Application;

public interface IPosterStorage
{
    Task<string> SaveAsync(int movieId, Stream content, string fileName);
}
