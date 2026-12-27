namespace MovieAsap.Application.Movies.CreateMovie;

public sealed record CreateMovieCommand(string Title, int ReleaseYear, string Description, string Genre, int DurationInMinutes);