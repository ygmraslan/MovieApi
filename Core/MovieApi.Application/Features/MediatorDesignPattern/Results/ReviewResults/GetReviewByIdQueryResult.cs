namespace MovieApi.Application.Features.MediatorDesignPattern.Results.ReviewResults;

public class GetReviewByIdQueryResult
{
    public int ReviewId { get; set; }
    public string ReviewComment { get; set; }
    public int UserRating { get; set; }
    public DateTime ReviewDate { get; set; }
    public bool Status { get; set; }
    public int MovieId { get; set; }
    public string MovieTitle { get; set; }
}
