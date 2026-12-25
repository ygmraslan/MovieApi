using MovieApi.Application.Exceptions;
using MovieApi.Application.Features.CQRSDesignPattern.Queries.CategoryQueries;
using MovieApi.Application.Features.CQRSDesignPattern.Results.CategoryResults;
using MovieApi.Persistance.Context;

namespace MovieApi.Application.Features.CQRSDesignPattern.Handlers.CategoryHandlers;

public class GetCategoryByIdQueryHandler
{
    private readonly MovieContext _context;

    public GetCategoryByIdQueryHandler(MovieContext context)
    {
        _context = context;
    }

    public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery query)
    {
        var value=await _context.Categories.FindAsync(query.CategoryId)
            ?? throw new NotFoundException($"Category {query.CategoryId} was not found.");
        return new GetCategoryByIdQueryResult
        {
            CategoryId = value.CategoryId,
            CategoryName = value.CategoryName
        };
    }
}