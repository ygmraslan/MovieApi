using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.ReviewCommands;

public class RemoveReviewCommand : IRequest
{
    public int ReviewId { get; set; }

    public RemoveReviewCommand(int reviewId)
    {
        ReviewId = reviewId;
    }
}
