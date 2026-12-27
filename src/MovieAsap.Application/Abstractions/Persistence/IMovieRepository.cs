using MovieAsap.Domain.Movies;
using MovieAsap.Application.Common;

namespace MovieAsap.Application.Abstractions.Persistence;

public interface IMovieRepository
{
    Task<Movie?> GetByIdAsync(MovieId id, CancellationToken cancellationToken = default);
    Task<PagedList<Movie>> GetPagedListAsync(int page, int pageSize, string? searchTerm, Genre? genre, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(MovieId id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByTitleAsync(string title, int releaseYear, MovieId? excludeId = null, CancellationToken cancellationToken = default);
    void Add(Movie movie);
    void Update(Movie movie);
    void Remove(Movie movie);

}
