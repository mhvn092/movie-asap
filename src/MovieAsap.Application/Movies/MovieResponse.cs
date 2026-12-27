namespace MovieAsap.Application.Movies;

public sealed record MovieResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required int ReleaseYear { get; init; }
    public required string Description { get; init; }
    public required string Genre { get; init; }
    public required int DurationInMinutes { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime UpdatedAt { get; init; }
}
