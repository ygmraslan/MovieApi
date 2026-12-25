namespace MovieApi.Application.Features.CQRSDesignPattern.Results.MovieResults;

public class GetMovieByIdQueryResult
{
    public int MovieId { get; set; }
    public string Title { get; set; }
    public string CoverImageUrl { get; set; }
    public decimal Rating { get; set; }
    public string Description { get; set; }
    public int Duration { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string CreatedYear {get; set;}
    public bool Status { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int ReviewCount { get; set; }
    public double? AverageUserRating { get; set; }
    public List<MovieTagResult> Tags { get; set; }
    public List<MovieCastResult> Casts { get; set; }
}