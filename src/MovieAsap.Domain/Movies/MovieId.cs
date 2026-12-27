namespace MovieAsap.Domain.Movies;

public readonly record struct MovieId(Guid Value)
{
    public static MovieId New() => new(Guid.CreateVersion7());
    public static MovieId Empty => new(Guid.Empty);
}
