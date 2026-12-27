using MovieAsap.Application.Abstractions.Messaging;
using MovieAsap.Application.Abstractions.Persistence;
using MovieAsap.Application.Common;
using MovieAsap.Domain.Movies;

namespace MovieAsap.Application.Movies.GetMovieById;

public sealed class GetMovieByIdQueryHandler(IMovieRepository movieRepository)
    : IQueryHandler<GetMovieByIdQuery, MovieResponse>
{
    public async Task<Result<MovieResponse>> HandleAsync(
        GetMovieByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var movieId = new MovieId(query.Id);
        var movie = await movieRepository.GetByIdAsync(movieId, cancellationToken);

        return movie is null
            ? Result.Failure<MovieResponse>(MovieErrors.NotFound(movieId))
            : Result.Success(movie.ToResponse());
    }
}