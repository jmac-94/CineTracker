using CineTrack.Application.Dtos;

namespace CineTrack.Application;

public interface IRecommendationService
{
    Task<List<MovieDto>> GetRecommendationsAsync(string? genre, int? minYear, double? minRating, int top);
}
