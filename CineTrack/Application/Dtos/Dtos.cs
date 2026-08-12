using System.ComponentModel.DataAnnotations;

namespace CineTrack.Application.Dtos;

public record GenreDto(int Id, string Name);

public record MovieDto(int Id, string Title, int Year, string Genre, double AverageRating, string? PosterUrl);

public record ReviewDto(int Id, int Rating, string? Comment, DateTime CreatedAt);

public record MovieDetailDto(
    int Id, string Title, int Year, string Genre, double AverageRating, string? PosterUrl,
    IReadOnlyList<ReviewDto> Reviews);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

public class CreateMovieDto
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Range(1888, 2100)]        public int Year { get; set; }
    [Required]                 public int GenreId { get; set; }
}

public class CreateReviewDto
{
    [Required]       public int MovieId { get; set; }
    [Range(1, 5)]    public int Rating { get; set; }
    [MaxLength(500)] public string? Comment { get; set; }
}

public class LoginDto
{
    [Required] public string Username { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public record TokenDto(string Token, DateTime ExpiresAt);
