using System.ComponentModel.DataAnnotations;

namespace MovieApi.Application.Features.CQRSDesignPattern.Queries.MovieQueries;

public class SearchMovieQuery
{
    [StringLength(200)]
    public string? Title { get; set; }
    public int? CategoryId { get; set; }
    public int? TagId { get; set; }
    public int? CastId { get; set; }

    [Range(0, 10)]
    public decimal? MinRating { get; set; }

    [Range(1, 100000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
