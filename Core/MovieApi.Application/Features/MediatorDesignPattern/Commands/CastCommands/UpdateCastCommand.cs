using System.ComponentModel.DataAnnotations;
using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.CastCommands;

public class UpdateCastCommand:IRequest
{
    public int CastId { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; }
    [Required, StringLength(100)]
    public string Surname { get; set; }
    [Required, Url]
    public string ImageUrl { get; set; }
    public string? Overview { get; set; }
    public string? Biography { get; set; }
}