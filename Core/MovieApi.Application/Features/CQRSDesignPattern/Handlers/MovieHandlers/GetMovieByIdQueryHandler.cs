using MovieApi.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Features.CQRSDesignPattern.Queries.MovieQueries;
using MovieApi.Application.Features.CQRSDesignPattern.Results.MovieResults;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers;

public class GetMovieByIdQueryHandler
{
    private readonly MovieContext _context;

    public GetMovieByIdQueryHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task<GetMovieByIdQueryResult> Handle(GetMovieByIdQuery query)
    {
        var value = await _context.Movies.Where(x => x.MovieId == query.MovieId).Select(x => new GetMovieByIdQueryResult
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
            CategoryName = x.Category != null ? x.Category.CategoryName : null,
            ReviewCount = x.Reviews.Count(r => r.Status),
            AverageUserRating = x.Reviews.Where(r => r.Status).Average(r => (double?)r.UserRating),
            Tags = x.Tags.Select(t => new MovieTagResult { TagId = t.TagId, Title = t.Title }).ToList(),
            Casts = x.Casts.Select(c => new MovieCastResult { CastId = c.CastId, Title = c.Title, Name = c.Name, Surname = c.Surname }).ToList()
        }).FirstOrDefaultAsync();

        return value ?? throw new NotFoundException($"Movie {query.MovieId} was not found.");
    }
}
