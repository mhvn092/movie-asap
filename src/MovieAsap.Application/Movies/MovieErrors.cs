using MovieAsap.Application.Common;
using MovieAsap.Domain.Movies;

namespace MovieAsap.Application.Movies;

public static class MovieErrors
{
    public static AppError NotFound(MovieId id) => AppError.NotFound(
        "MOVIE_NOT_FOUND", $"Movie with ID '{id.Value}' was not found.");

    public static AppError AlreadyExists(string title, int releaseYear) => AppError.Conflict(
        "MOVIE_ALREADY_EXISTS", $"Movie with title '{title}' and release year '{releaseYear}' already exists.");

    public static AppError InvalidGenre(string genre) => AppError.Validation(
        "MOVIE_INVALID_GENRE", $"Genre '{genre}' is not valid.");

    public static AppError InvalidReleaseYear(int releaseYear) => AppError.Validation(
        "MOVIE_INVALID_RELEASE_YEAR", $"Release year '{releaseYear}' is not valid.");

    public static AppError InvalidTitle(string title) => AppError.Validation(
        "MOVIE_INVALID_TITLE", $"Title '{title}' is not valid.");

    public static AppError InvalidDescription(string description) => AppError.Validation(
        "MOVIE_INVALID_DESCRIPTION", $"Description '{description}' is not valid.");

}
