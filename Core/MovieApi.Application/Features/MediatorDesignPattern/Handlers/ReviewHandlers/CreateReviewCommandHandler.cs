using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.ReviewCommands;
using MovieApi.Domain.Entities;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.ReviewHandlers;

public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand>
{
    private readonly MovieContext _context;

    public CreateReviewCommandHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        if (!await _context.Movies.AnyAsync(x => x.MovieId == request.MovieId, cancellationToken))
            throw new BadRequestException($"Movie {request.MovieId} does not exist.");

        // New reviews wait for approval, so the caller cannot set Status or ReviewDate.
        _context.Reviews.Add(new Review
        {
            MovieId = request.MovieId,
            ReviewComment = request.ReviewComment,
            UserRating = request.UserRating,
            ReviewDate = DateTime.UtcNow,
            Status = false
        });
        await _context.SaveChangesAsync(cancellationToken);
    }
}
