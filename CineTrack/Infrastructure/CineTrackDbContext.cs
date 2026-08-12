using CineTrack.Domain;
using Microsoft.EntityFrameworkCore;

namespace CineTrack.Infrastructure;

public class CineTrackDbContext : DbContext
{
    public CineTrackDbContext(DbContextOptions<CineTrackDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Sci-Fi" },
            new Genre { Id = 2, Name = "Drama" },
            new Genre { Id = 3, Name = "Acción" });

        b.Entity<Movie>().HasData(
            new Movie { Id = 1, Title = "Inception",          Year = 2010, GenreId = 1, AverageRating = 4.8 },
            new Movie { Id = 2, Title = "Interstellar",       Year = 2014, GenreId = 1, AverageRating = 4.7 },
            new Movie { Id = 3, Title = "The Godfather",      Year = 1972, GenreId = 2, AverageRating = 4.9 },
            new Movie { Id = 4, Title = "Parasite",           Year = 2019, GenreId = 2, AverageRating = 4.6 },
            new Movie { Id = 5, Title = "Mad Max: Fury Road", Year = 2015, GenreId = 3, AverageRating = 4.5 },
            new Movie { Id = 6, Title = "John Wick",          Year = 2014, GenreId = 3, AverageRating = 4.2 });
    }
}
