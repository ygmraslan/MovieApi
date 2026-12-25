using MovieApi.Application.Exceptions;
using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.CastCommands;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.CastHandler;

public class RemoveCastCommandHandler: IRequestHandler<RemoveCastCommand>
{
    private readonly MovieContext _context;
    public RemoveCastCommandHandler(MovieContext context)
    {
        _context = context;
    }
    
    public async Task Handle(RemoveCastCommand request, CancellationToken cancellationToken)
    {
        var values = await _context.Casts.FindAsync(request.CastId)
            ?? throw new NotFoundException($"Cast {request.CastId} was not found.");
        _context.Casts.Remove(values);
        await _context.SaveChangesAsync();
    }
}