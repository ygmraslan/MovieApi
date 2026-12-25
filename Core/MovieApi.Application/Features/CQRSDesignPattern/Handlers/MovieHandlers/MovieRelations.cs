using Microsoft.EntityFrameworkCore;
using MovieApi.Application.Exceptions;
using MovieApi.Domain.Entities;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.MovieHandlers;

/// <summary>Connects a movie to its category, tags and cast, and rejects ids that do not exist.</summary>
internal static class MovieRelations
{
    public static async Task SetAsync(MovieContext context, Movie movie, int? categoryId, List<int> tagIds, List<int> castIds)
    {
        if (categoryId is not null && !await context.Categories.AnyAsync(x => x.CategoryId == categoryId))
            throw new BadRequestException($"Category {categoryId} does not exist.");

        var tags = await context.Tags.Where(x => tagIds.Contains(x.TagId)).ToListAsync();
        var missingTags = tagIds.Except(tags.Select(x => x.TagId)).ToList();
        if (missingTags.Count > 0)
            throw new BadRequestException($"Tags do not exist: {string.Join(", ", missingTags)}.");

        var casts = await context.Casts.Where(x => castIds.Contains(x.CastId)).ToListAsync();
        var missingCasts = castIds.Except(casts.Select(x => x.CastId)).ToList();
        if (missingCasts.Count > 0)
            throw new BadRequestException($"Casts do not exist: {string.Join(", ", missingCasts)}.");

        movie.CategoryId = categoryId;
        movie.Tags = tags;
        movie.Casts = casts;
    }
}
