using System.ComponentModel.DataAnnotations;
using MediatR;

namespace MovieApi.Application.Features.MediatorDesignPattern.Commands.TagCommands;

public class CreateTagCommand:IRequest
{
    [Required, StringLength(100)]
    public string Title { get; set; }
}