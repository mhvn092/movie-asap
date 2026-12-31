using Microsoft.AspNetCore.Mvc;
using MovieAsap.Application.Abstractions.Messaging;
using MovieAsap.Application.Common;
using MovieAsap.Application.Movies;
using MovieAsap.Application.Movies.CreateMovie;
using MovieAsap.Application.Movies.GetMovieById;

namespace MovieAsap.Api.Controllers;

[ApiController]
[Route("api/movies")]
public sealed class MoviesController(
    ICommandHandler<CreateMovieCommand, MovieResponse> createMovieHandler,
    IQueryHandler<GetMovieByIdQuery, MovieResponse> getMovieByIdHandler)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<MovieResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateMovieCommand command,
        CancellationToken cancellationToken)
    {
        var result = await createMovieHandler.HandleAsync(command, cancellationToken);

        if (result.IsFailure)
            return ToProblem(result.Error);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.Id },
            result.Value);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<MovieResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await getMovieByIdHandler.HandleAsync(new GetMovieByIdQuery(id), cancellationToken);

        return result.IsFailure
            ? ToProblem(result.Error)
            : Ok(result.Value);
    }

    private ObjectResult ToProblem(AppError error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            statusCode: statusCode,
            title: error.Code,
            detail: error.Description);
    }
}