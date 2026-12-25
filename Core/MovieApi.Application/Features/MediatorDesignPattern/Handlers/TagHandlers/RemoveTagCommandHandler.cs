using MovieApi.Application.Exceptions;
using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommands;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.TagHandler;

public class RemoveTagCommandHandler:IRequestHandler<RemoveTagCommand>
{
    private readonly MovieContext _context;
    public RemoveTagCommandHandler(MovieContext context)
    {
        _context = context;
    }
    
    public async Task Handle(RemoveTagCommand request, CancellationToken cancellationToken)
    {
        var values = await _context.Tags.FindAsync(request.TagId)
            ?? throw new NotFoundException($"Tag {request.TagId} was not found.");
        _context.Tags.Remove(values);
        await _context.SaveChangesAsync();
    }
}