using System.ComponentModel.DataAnnotations;
using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommands;

public class UpdateTagCommand:IRequest
{
    public int TagId { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; }
}