using MovieAsap.Application.Abstractions.Messaging;
using MovieAsap.Application.Abstractions.Persistence;
using MovieAsap.Application.Common;
using MovieAsap.Domain.Movies;
using FluentValidation;

namespace MovieAsap.Application.Movies.CreateMovie;

public sealed class CreateMovieCommandHandler(IMovieRepository movieRepository, IUnitOfWork unitOfWork, IValidator<CreateMovieCommand> validator, TimeProvider timeProvider) : ICommandHandler<CreateMovieCommand, MovieResponse>
{
    public async Task<Result<MovieResponse>> HandleAsync(CreateMovieCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            var message = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result.Failure<MovieResponse>(AppError.Validation("Movies.Validation", message));
        }

        var title = command.Title.Trim();
        var exists = await movieRepository.ExistsByTitleAsync(title, command.ReleaseYear, null, cancellationToken);
        if (exists)
        {
            return Result.Failure<MovieResponse>(MovieErrors.AlreadyExists(title, command.ReleaseYear));
        }

        var utcNow = timeProvider.GetUtcNow().UtcDateTime;

        var movie = Movie.Create(
            title,
            command.Description,
            command.ReleaseYear,
            command.DurationInMinutes,
            Enum.Parse<Genre>(command.Genre, ignoreCase: true),
            utcNow
        );

        movieRepository.Add(movie);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(movie.ToResponse());


    }
}
