namespace MovieApi.Application.Features.MediatorDesignPattern.Results.ReviewResults;

public class GetReviewByMovieIdQueryResult
{
    public int ReviewId { get; set; }
    public string ReviewComment { get; set; }
    public int UserRating { get; set; }
    public DateTime ReviewDate { get; set; }
}
