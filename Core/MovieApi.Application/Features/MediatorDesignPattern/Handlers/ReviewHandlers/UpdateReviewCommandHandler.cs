using MediatR;
using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.ReviewCommands;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.ReviewHandlers;

public class UpdateReviewCommandHandler : IRequestHandler<UpdateReviewCommand>
{
    private readonly MovieContext _context;

    public UpdateReviewCommandHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
    {
        var value = await _context.Reviews.FindAsync([request.ReviewId], cancellationToken)
            ?? throw new NotFoundException($"Review {request.ReviewId} was not found.");
        value.ReviewComment = request.ReviewComment;
        value.UserRating = request.UserRating;
        value.Status = request.Status;
        await _context.SaveChangesAsync(cancellationToken);
    }
}
