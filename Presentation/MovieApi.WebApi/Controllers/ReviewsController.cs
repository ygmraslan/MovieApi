using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Application.Features.MediatorDesignPattern.Commands.ReviewCommands;
using MovieApi.Application.Features.MediatorDesignPattern.Queries.ReviewQueries;

namespace MovieApi.WebApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReviewsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ReviewList()
    {
        var values = await _mediator.Send(new GetReviewQuery());
        return Ok(values);
    }

    [HttpGet("GetReview")]
    public async Task<IActionResult> GetReview(int id)
    {
        var value = await _mediator.Send(new GetReviewByIdQuery(id));
        return Ok(value);
    }

    [HttpGet("GetReviewsByMovie")]
    public async Task<IActionResult> GetReviewsByMovie(int movieId)
    {
        var values = await _mediator.Send(new GetReviewByMovieIdQuery(movieId));
        return Ok(values);
    }

    [HttpPost]
    public async Task<IActionResult> CreateReview(CreateReviewCommand command)
    {
        await _mediator.Send(command);
        return Ok("Review has been received and is waiting for approval.");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateReview(UpdateReviewCommand command)
    {
        await _mediator.Send(command);
        return Ok("Updating transaction successful!");
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await _mediator.Send(new RemoveReviewCommand(id));
        return Ok("Removing transaction successful!");
    }
}
