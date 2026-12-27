using MovieAsap.Domain.Common;
using MovieAsap.Domain.Movies;

namespace MovieAsap.Domain.UnitTests.Movies;

public sealed class MovieTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_ShouldSetPropertiesAndRaiseDomainEvent_WhenInputIsValid()
    {
        // Arrange — inputs
        const string title = "  Inception  ";
        const string description = "  Dream heist  ";

        // Act — call the system under test
        var movie = Movie.Create(title, description, 2010, 148, Genre.ScienceFiction, Now);

        // Assert — verify outcome
        Assert.NotEqual(MovieId.Empty, movie.Id);
        Assert.Equal("Inception", movie.Title);
        Assert.Equal("Dream heist", movie.Description);
        Assert.Equal(2010, movie.ReleaseYear);
        Assert.Equal(148, movie.DurationInMinutes);
        Assert.Equal(Genre.ScienceFiction, movie.Genre);
        Assert.Equal(Now, movie.CreatedAtUtc);
        Assert.Equal(Now, movie.UpdatedAtUtc);

        var domainEvent = Assert.Single(movie.DomainEvents);
        var createdEvent = Assert.IsType<MovieCreatedDomainEvent>(domainEvent);
        Assert.Equal(movie.Id, createdEvent.MovieId);
        Assert.Equal(Now, createdEvent.OccurredOnUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldThrowDomainException_WhenTitleIsEmpty(string invalidTitle)
    {
        // Act & Assert
        Assert.Throws<DomainException>(() =>
            Movie.Create(invalidTitle, "Some description", 2010, 120, Genre.Drama, Now));
    }

    [Fact]
    public void Create_ShouldThrowDomainException_WhenTitleIsTooLong()
    {
        var invalidTitle = new string('a', Movie.MaxTitleLength + 1);

        Assert.Throws<DomainException>(() =>
            Movie.Create(invalidTitle, "Some description", 2010, 120, Genre.Drama, Now));
    }

    [Fact]
    public void Create_ShouldTrimTitleBeforeCheckingLength_WhenInputHasSurroundingWhitespace()
    {
        var titleWithWhitespace = $"  {new string('a', Movie.MaxTitleLength)}  ";

        var movie = Movie.Create(titleWithWhitespace, "Some description", 2010, 120, Genre.Drama, Now);

        Assert.Equal(Movie.MaxTitleLength, movie.Title.Length);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldThrowDomainException_WhenDescriptionIsEmpty(string invalidDescription)
    {
        Assert.Throws<DomainException>(() =>
            Movie.Create("Inception", invalidDescription, 2010, 120, Genre.Drama, Now));
    }

    [Fact]
    public void Create_ShouldThrowDomainException_WhenDescriptionIsTooLong()
    {
        var invalidDescription = new string('a', Movie.MaxDescriptionLength + 1);

        Assert.Throws<DomainException>(() =>
            Movie.Create("Inception", invalidDescription, 2010, 120, Genre.Drama, Now));
    }

    [Theory]
    [InlineData(Movie.MinReleaseYear - 1)]
    [InlineData(2032)]
    public void Create_ShouldThrowDomainException_WhenReleaseYearIsInvalid(int invalidReleaseYear)
    {
        Assert.Throws<DomainException>(() =>
            Movie.Create("Inception", "Some description", invalidReleaseYear, 120, Genre.Drama, Now));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(Movie.MaxDurationInMinutes + 1)]
    public void Create_ShouldThrowDomainException_WhenDurationIsInvalid(int invalidDuration)
    {
        Assert.Throws<DomainException>(() =>
            Movie.Create("Inception", "Some description", 2010, invalidDuration, Genre.Drama, Now));
    }

    [Fact]
    public void Create_ShouldThrowDomainException_WhenGenreIsInvalid()
    {
        const Genre invalidGenre = (Genre)999;

        Assert.Throws<DomainException>(() =>
            Movie.Create("Inception", "Some description", 2010, 120, invalidGenre, Now));
    }

    [Fact]
    public void UpdateDetails_ShouldUpdatePropertiesAndTimestamp_WhenInputIsValid()
    {
        // Arrange
        var movie = Movie.Create("Inception", "Dream heist", 2010, 148, Genre.ScienceFiction, Now);
        var originalId = movie.Id;
        var updatedAt = Now.AddHours(1);

        // Act
        movie.UpdateDetails("  Interstellar  ", "  Space rescue  ", 2014, 169, Genre.Adventure, updatedAt);

        // Assert
        Assert.Equal(originalId, movie.Id);
        Assert.Equal("Interstellar", movie.Title);
        Assert.Equal("Space rescue", movie.Description);
        Assert.Equal(2014, movie.ReleaseYear);
        Assert.Equal(169, movie.DurationInMinutes);
        Assert.Equal(Genre.Adventure, movie.Genre);
        Assert.Equal(Now, movie.CreatedAtUtc);
        Assert.Equal(updatedAt, movie.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateDetails_ShouldThrowDomainException_WhenInputIsInvalid()
    {
        var movie = Movie.Create("Inception", "Dream heist", 2010, 148, Genre.ScienceFiction, Now);

        Assert.Throws<DomainException>(() =>
            movie.UpdateDetails("", "Updated description", 2014, 169, Genre.Adventure, Now.AddHours(1)));
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        // Arrange
        var movie = Movie.Create("Inception", "Dream heist", 2010, 148, Genre.ScienceFiction, Now);

        // Act
        movie.ClearDomainEvents();

        // Assert
        Assert.Empty(movie.DomainEvents);
    }
}