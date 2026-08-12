namespace CineTrack.Domain;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
    public string? PosterUrl { get; set; }
    public double AverageRating { get; set; }
    public List<Review> Reviews { get; set; } = new();
}
