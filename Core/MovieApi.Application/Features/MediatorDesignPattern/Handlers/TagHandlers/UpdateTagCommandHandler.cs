using MovieApi.Application.Exceptions;
using MediatR;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommands;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.MediatorDesignPattern.Handlers.TagHandlers;

public class UpdateTagCommandHandler: IRequestHandler<UpdateTagCommand>
{
    private readonly MovieContext _context;

    public UpdateTagCommandHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateTagCommand request, CancellationToken cancellationToken)
    {
        var values = await _context.Tags.FindAsync(request.TagId)
            ?? throw new NotFoundException($"Tag {request.TagId} was not found.");
        values.Title = request.Title;
        await _context.SaveChangesAsync();
    }
}
    