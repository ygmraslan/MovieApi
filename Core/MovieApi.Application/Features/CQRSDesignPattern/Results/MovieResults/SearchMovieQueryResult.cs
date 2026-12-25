namespace MovieApi.Application.Features.CQRSDesignPattern.Results.MovieResults;

public class SearchMovieQueryResult
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public List<GetMovieQueryResult> Movies { get; set; }
}
