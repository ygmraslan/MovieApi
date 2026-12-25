using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.ReviewQueries;
using MovieApi.Application.Features.MediatorDesignPattern.Results.ReviewResults;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.ReviewHandlers;

public class GetReviewQueryHandler : IRequestHandler<GetReviewQuery, List<GetReviewQueryResult>>
{
    private readonly MovieContext _context;

    public GetReviewQueryHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task<List<GetReviewQueryResult>> Handle(GetReviewQuery request, CancellationToken cancellationToken)
    {
        return await _context.Reviews.OrderByDescending(x => x.ReviewDate).Select(x => new GetReviewQueryResult
        {
            ReviewId = x.ReviewId,
            ReviewComment = x.ReviewComment,
            UserRating = x.UserRating,
            ReviewDate = x.ReviewDate,
            Status = x.Status,
            MovieId = x.MovieId,
            MovieTitle = x.Movie.Title
        }).ToListAsync(cancellationToken);
    }
}
