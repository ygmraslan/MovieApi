using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.CategoryHandlers;

public class RemoveCategoryCommandHandler
{
    private readonly MovieContext _context;

    public RemoveCategoryCommandHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task Handle(RemoveCategoryCommand command)
    {
        var value = await _context.Categories.FindAsync(command.CategoryId)
            ?? throw new NotFoundException($"Category {command.CategoryId} was not found.");
        if (await _context.Movies.AnyAsync(x => x.CategoryId == command.CategoryId))
            throw new ConflictException("This category still has movies. Move or delete them first.");

        _context.Categories.Remove(value);
        await _context.SaveChangesAsync();
    }
}