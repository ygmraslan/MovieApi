using System.ComponentModel.DataAnnotations;
namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands;

public class CreateCategoryCommand
{
    [Required, StringLength(100)]
    public string CategoryName { get; set; }
}