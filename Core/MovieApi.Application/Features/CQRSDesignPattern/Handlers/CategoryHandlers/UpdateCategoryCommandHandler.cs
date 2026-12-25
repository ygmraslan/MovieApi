using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands;
using MovieApi.Persistance.Context;


namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.CategoryHandlers;

public class UpdateCategoryCommandHandler
{
    private readonly MovieContext _context;

    public UpdateCategoryCommandHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateCategoryCommand command)
    {
        var value = await _context.Categories.FindAsync(command.CategoryId)
            ?? throw new NotFoundException($"Category {command.CategoryId} was not found.");
        value.CategoryName = command.CategoryName;
        await _context.SaveChangesAsync();
    }
}