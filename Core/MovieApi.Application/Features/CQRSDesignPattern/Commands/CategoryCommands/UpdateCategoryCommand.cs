using System.ComponentModel.DataAnnotations;
namespace MovieApi.Application.Features.CQRSDesignPattern.Commands.CategoryCommands;

public class UpdateCategoryCommand
{
    public int CategoryId { get; set; }
    [Required, StringLength(100)]
    public string CategoryName { get; set; }
}