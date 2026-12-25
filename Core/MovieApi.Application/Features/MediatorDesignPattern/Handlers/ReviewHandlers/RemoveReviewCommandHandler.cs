using MediatR;
using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.ReviewCommands;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.ReviewHandlers;

public class RemoveReviewCommandHandler : IRequestHandler<RemoveReviewCommand>
{
    private readonly MovieContext _context;

    public RemoveReviewCommandHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task Handle(RemoveReviewCommand request, CancellationToken cancellationToken)
    {
        var value = await _context.Reviews.FindAsync([request.ReviewId], cancellationToken)
            ?? throw new NotFoundException($"Review {request.ReviewId} was not found.");
        _context.Reviews.Remove(value);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
