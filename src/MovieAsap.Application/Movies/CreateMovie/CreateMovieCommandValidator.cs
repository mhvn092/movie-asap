using FluentValidation;

using MovieAsap.Domain.Movies;

namespace MovieAsap.Application.Movies.CreateMovie;

public class CreateMovieCommandValidator : AbstractValidator<CreateMovieCommand>
{
    public CreateMovieCommandValidator(TimeProvider timeProvider)
    {
        var maxYear = timeProvider.GetUtcNow().Year + 5;

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(Movie.MaxTitleLength).WithMessage($"Title must not exceed {Movie.MaxTitleLength} characters.");

        RuleFor(x => x.ReleaseYear)
            .InclusiveBetween(Movie.MinReleaseYear, maxYear).WithMessage($"Release year must be between 1888 and {maxYear}.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(Movie.MaxDescriptionLength).WithMessage($"Description must not exceed {Movie.MaxDescriptionLength} characters.");

        RuleFor(x => x.Genre)
            .NotEmpty().WithMessage("Genre is required.")
            .Must(genre => Enum.TryParse<Genre>(genre, true, out var parsed) && Enum.IsDefined(parsed)).WithMessage("Genre must be a valid genre.");

        RuleFor(x => x.DurationInMinutes)
            .InclusiveBetween(1, Movie.MaxDurationInMinutes).WithMessage($"Duration in minutes must be between 1 and {Movie.MaxDurationInMinutes}.");
    }
}
