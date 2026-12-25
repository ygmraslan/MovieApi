using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.ReviewQueries;
using MovieApi.Application.Features.MediatorDesignPattern.Results.ReviewResults;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.ReviewHandlers;

public class GetReviewByMovieIdQueryHandler : IRequestHandler<GetReviewByMovieIdQuery, List<GetReviewByMovieIdQueryResult>>
{
    private readonly MovieContext _context;

    public GetReviewByMovieIdQueryHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task<List<GetReviewByMovieIdQueryResult>> Handle(GetReviewByMovieIdQuery request, CancellationToken cancellationToken)
    {
        if (!await _context.Movies.AnyAsync(x => x.MovieId == request.MovieId, cancellationToken))
            throw new NotFoundException($"Movie {request.MovieId} was not found.");

        // Only approved reviews are listed under a movie.
        return await _context.Reviews
            .Where(x => x.MovieId == request.MovieId && x.Status)
            .OrderByDescending(x => x.ReviewDate)
            .Select(x => new GetReviewByMovieIdQueryResult
        {
            ReviewId = x.ReviewId,
            ReviewComment = x.ReviewComment,
            UserRating = x.UserRating,
            ReviewDate = x.ReviewDate
        }).ToListAsync(cancellationToken);
    }
}
