using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers;

public class UpdateMovieCommandHandler
{
    private readonly MovieContext _context;

    public UpdateMovieCommandHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateMovieCommand command)
    {
        var value = await _context.Movies
            .Include(x => x.Tags)
            .Include(x => x.Casts)
            .FirstOrDefaultAsync(x => x.MovieId == command.MovieId)
            ?? throw new NotFoundException($"Movie {command.MovieId} was not found.");
        value.CoverImageUrl = command.CoverImageUrl;
        value.Title = command.Title;
        value.Description = command.Description;
        value.CreatedYear=command.CreatedYear;
        value.ReleaseDate = command.ReleaseDate;
        value.Duration = command.Duration;
        value.Rating = command.Rating;
        value.Status = command.Status;
        await MovieRelations.SetAsync(_context, value, command.CategoryId, command.TagIds, command.CastIds);

       await _context.SaveChangesAsync();
    }
}