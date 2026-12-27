using MovieAsap.Domain.Movies;

namespace MovieAsap.Application.Movies;

public static class MovieMappings
{
    public static MovieResponse ToResponse(this Movie movie)
    {
        return new MovieResponse
        {
            Id = movie.Id.Value,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            Description = movie.Description,
            Genre = MapGenre(movie.Genre),
            DurationInMinutes = movie.DurationInMinutes,
            CreatedAt = movie.CreatedAtUtc,
            UpdatedAt = movie.UpdatedAtUtc
        };
    }
    public static string MapGenre(Genre genre) => genre switch
    {
        _ => Enum.IsDefined(genre)
            ? genre.ToString()
            : throw new ArgumentOutOfRangeException(nameof(genre), $"Not expected genre value: {genre}")
    };
}
