using MovieAsap.Domain.Common;

namespace MovieAsap.Domain.Movies;

public sealed class Movie
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 2000;
    public const int MaxDurationInMinutes = 1440; // 24 hours
    public const int MinReleaseYear = 1888; // The year of the first known film


    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();

    public MovieId Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int ReleaseYear { get; private set; }
    public int DurationInMinutes { get; private set; }
    public Genre Genre { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    private Movie() { } // For EF Core

    public static Movie Create(string title, string description, int releaseYear, int durationInMinutes, Genre genre, DateTime utcNow)
    {
        Validate(title, description, releaseYear, durationInMinutes, genre, utcNow);

        var movie = new Movie
        {
            Id = MovieId.New(),
            Title = title.Trim(),
            Description = description.Trim(),
            ReleaseYear = releaseYear,
            DurationInMinutes = durationInMinutes,
            Genre = genre,
            CreatedAtUtc = utcNow,
            UpdatedAtUtc = utcNow
        };

        movie._domainEvents.Add(new MovieCreatedDomainEvent(movie.Id, utcNow));
        return movie;
    }

    public void UpdateDetails(string title, string description, int releaseYear, int durationInMinutes, Genre genre, DateTime utcNow)
    {
        Validate(title, description, releaseYear, durationInMinutes, genre, utcNow);

        Title = title.Trim();
        Description = description.Trim();
        ReleaseYear = releaseYear;
        DurationInMinutes = durationInMinutes;
        Genre = genre;
        UpdatedAtUtc = utcNow;
    }

    private static void Validate(string title, string description, int releaseYear, int durationInMinutes, Genre genre, DateTime utcNow)
    {

        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > MaxTitleLength)
            throw new DomainException($"Title cannot be empty or exceed {MaxTitleLength} characters.");
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > MaxDescriptionLength)
            throw new DomainException($"Description cannot be empty or exceed {MaxDescriptionLength} characters.");

        if (releaseYear < MinReleaseYear || releaseYear > utcNow.Year + 5)
            throw new DomainException("Release year is invalid.");

        if (durationInMinutes <= 0 || durationInMinutes > MaxDurationInMinutes)
            throw new DomainException($"Duration must be between 1 and {MaxDurationInMinutes} minutes.");

        if (!Enum.IsDefined(genre))
            throw new DomainException("Invalid genre.");
    }
}
