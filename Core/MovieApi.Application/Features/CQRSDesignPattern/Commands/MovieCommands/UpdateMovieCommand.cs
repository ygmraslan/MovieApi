using System.ComponentModel.DataAnnotations;
namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.MovieCommands;

public class UpdateMovieCommand
{
    public int MovieId { get; set; }
    [Required, StringLength(200)]
    public string Title { get; set; }
    [Required, Url]
    public string CoverImageUrl { get; set; }
    [Range(0, 10)]
    public decimal Rating { get; set; }
    [Required, StringLength(4000)]
    public string Description { get; set; }
    [Range(1, 1000)]
    public int Duration { get; set; }
    public DateTime ReleaseDate { get; set; }
    [Required, RegularExpression(@"^\d{4}$", ErrorMessage = "CreatedYear must be a four digit year.")]
    public string CreatedYear {get; set;}
    public bool Status { get; set; }
    public int? CategoryId { get; set; }
    public List<int> TagIds { get; set; } = [];
    public List<int> CastIds { get; set; } = [];
}