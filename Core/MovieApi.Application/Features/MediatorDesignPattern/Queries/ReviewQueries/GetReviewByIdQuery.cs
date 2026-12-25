using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Results.ReviewResults;

namespace MovieApi.Application.Features.MediatorDesignPattern.Queries.ReviewQueries;

public class GetReviewByIdQuery : IRequest<GetReviewByIdQueryResult>
{
    public int ReviewId { get; set; }

    public GetReviewByIdQuery(int reviewId)
    {
        ReviewId = reviewId;
    }
}
