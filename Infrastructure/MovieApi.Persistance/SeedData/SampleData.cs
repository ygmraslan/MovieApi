using MovieApi.Domain.Entities;
using MovieApi.Persistance.Context;

namespace MovieApi.Persistance.SeedData;

/// <summary>Fictional content for local development. Runs only while there are no movies.</summary>
public static class SampleData
{
    public static void Seed(MovieContext context)
    {
        if (context.Movies.Any()) return;

        var drama = new Category { CategoryName = "Drama" };
        var scienceFiction = new Category { CategoryName = "Science Fiction" };
        var family = new Category { CategoryName = "Family" };

        var space = new Tag { Title = "space" };
        var friendship = new Tag { Title = "friendship" };
        var smallTown = new Tag { Title = "small town" };

        var lead = new Cast { Name = "Sample", Surname = "Actor One", Title = "Actor", ImageUrl = "https://example.com/casts/1.jpg" };
        var support = new Cast { Name = "Sample", Surname = "Actor Two", Title = "Actor", ImageUrl = "https://example.com/casts/2.jpg" };
        var director = new Cast { Name = "Sample", Surname = "Director", Title = "Director", ImageUrl = "https://example.com/casts/3.jpg" };

        context.Movies.AddRange(
            new Movie
            {
                Title = "Beyond the Quiet Orbit", CoverImageUrl = "https://example.com/covers/1.jpg", Rating = 8.4m, Duration = 128,
                Description = "A repair crew finds a signal that should not exist.",
                ReleaseDate = new DateTime(2023, 3, 17), CreatedYear = "2022", Status = true,
                Category = scienceFiction, Tags = [space, friendship], Casts = [lead, director],
                Reviews =
                [
                    new Review { ReviewComment = "Slow start, great ending.", UserRating = 8, ReviewDate = new DateTime(2025, 1, 12), Status = true },
                    new Review { ReviewComment = "Beautiful visuals.", UserRating = 9, ReviewDate = new DateTime(2025, 2, 3), Status = true }
                ]
            },
            new Movie
            {
                Title = "The Last Bakery on Pine Street", CoverImageUrl = "https://example.com/covers/2.jpg", Rating = 7.6m, Duration = 104,
                Description = "Two siblings try to save the shop they grew up in.",
                ReleaseDate = new DateTime(2021, 10, 8), CreatedYear = "2021", Status = true,
                Category = drama, Tags = [smallTown], Casts = [lead, support]
            },
            new Movie
            {
                Title = "Paper Boats", CoverImageUrl = "https://example.com/covers/3.jpg", Rating = 7.1m, Duration = 92,
                Description = "Three children follow a river to the sea.",
                ReleaseDate = new DateTime(2024, 6, 21), CreatedYear = "2023", Status = true,
                Category = family, Tags = [friendship, smallTown], Casts = [support, director]
            },
            new Movie
            {
                Title = "Untitled Winter Project", CoverImageUrl = "https://example.com/covers/4.jpg", Rating = 0m, Duration = 1,
                Description = "Unpublished draft.",
                ReleaseDate = new DateTime(2026, 12, 1), CreatedYear = "2026", Status = false,
                Category = drama
            });

        context.SaveChanges();
    }
}
