using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.ReviewQueries;
using MovieApi.Application.Features.MediatorDesignPattern.Results.ReviewResults;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.ReviewHandlers;

public class GetReviewByIdQueryHandler : IRequestHandler<GetReviewByIdQuery, GetReviewByIdQueryResult>
{
    private readonly MovieContext _context;

    public GetReviewByIdQueryHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task<GetReviewByIdQueryResult> Handle(GetReviewByIdQuery request, CancellationToken cancellationToken)
    {
        var value = await _context.Reviews.Where(x => x.ReviewId == request.ReviewId).Select(x => new GetReviewByIdQueryResult
        {
            ReviewId = x.ReviewId,
            ReviewComment = x.ReviewComment,
            UserRating = x.UserRating,
            ReviewDate = x.ReviewDate,
            Status = x.Status,
            MovieId = x.MovieId,
            MovieTitle = x.Movie.Title
        }).FirstOrDefaultAsync(cancellationToken);

        return value ?? throw new NotFoundException($"Review {request.ReviewId} was not found.");
    }
}
