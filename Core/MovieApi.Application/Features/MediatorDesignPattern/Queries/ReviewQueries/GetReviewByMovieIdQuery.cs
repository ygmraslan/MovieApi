using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Results.ReviewResults;

namespace MovieApi.Application.Features.MediatorDesignPattern.Queries.ReviewQueries;

public class GetReviewByMovieIdQuery : IRequest<List<GetReviewByMovieIdQueryResult>>
{
    public int MovieId { get; set; }

    public GetReviewByMovieIdQuery(int movieId)
    {
        MovieId = movieId;
    }
}
