using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Features.CQRSDesignPattern.Queries.MovieQueries;
using MovieApi.Application.Features.CQRSDesignPattern.Results.MovieResults;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers;

public class SearchMovieQueryHandler
{
    private readonly MovieContext _context;

    public SearchMovieQueryHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task<SearchMovieQueryResult> Handle(SearchMovieQuery query)
    {
        // Only published movies are searchable.
        var movies = _context.Movies.Where(x => x.Status);

        if (!string.IsNullOrWhiteSpace(query.Title)) movies = movies.Where(x => x.Title.Contains(query.Title));
        if (query.CategoryId is not null) movies = movies.Where(x => x.CategoryId == query.CategoryId);
        if (query.TagId is not null) movies = movies.Where(x => x.Tags.Any(t => t.TagId == query.TagId));
        if (query.CastId is not null) movies = movies.Where(x => x.Casts.Any(c => c.CastId == query.CastId));
        if (query.MinRating is not null) movies = movies.Where(x => x.Rating >= query.MinRating);

        return new SearchMovieQueryResult
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = await movies.CountAsync(),
            Movies = await movies
                .OrderByDescending(x => x.ReleaseDate).ThenBy(x => x.MovieId)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(x => new GetMovieQueryResult
                {
                    MovieId = x.MovieId,
                    Title = x.Title,
                    ReleaseDate = x.ReleaseDate,
                    Description = x.Description,
                    CoverImageUrl = x.CoverImageUrl,
                    Rating = x.Rating,
                    CreatedYear = x.CreatedYear,
                    Duration = x.Duration,
                    Status = x.Status,
                    CategoryId = x.CategoryId,
                    CategoryName = x.Category != null ? x.Category.CategoryName : null
                }).ToListAsync()
        };
    }
}
