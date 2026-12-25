using System.ComponentModel.DataAnnotations;
using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.ReviewCommands;

public class UpdateReviewCommand : IRequest
{
    public int ReviewId { get; set; }

    [Required, StringLength(2000)]
    public string ReviewComment { get; set; }

    [Range(1, 10)]
    public int UserRating { get; set; }

    public bool Status { get; set; }
}
