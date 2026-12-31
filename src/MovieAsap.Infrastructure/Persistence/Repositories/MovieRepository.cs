using Microsoft.EntityFrameworkCore;

using MovieAsap.Application.Abstractions.Persistence;
using MovieAsap.Application.Common;
using MovieAsap.Domain.Movies;

namespace MovieAsap.Infrastructure.Persistence.Repositories;

internal sealed class MovieRepository(MovieAsapDbContext dbContext) : IMovieRepository
{
    public void Add(Movie movie)
    {
        dbContext.Movies.Add(movie);
    }

    public Task<bool> ExistsAsync(MovieId id, CancellationToken cancellationToken = default)
    {
        return dbContext.Movies.AnyAsync(m => m.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByTitleAsync(string title, int releaseYear, MovieId? excludeId = null, CancellationToken cancellationToken = default)
    {
        return dbContext.Movies.AnyAsync(m => m.Title == title && m.ReleaseYear == releaseYear && (!excludeId.HasValue || m.Id != excludeId.Value), cancellationToken);
    }

    public async Task<PagedList<Movie>> GetPagedListAsync(int page, int pageSize, string? searchTerm, Genre? genre, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Movies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var pattern = $"{searchTerm.Trim()}%";
            query = query.Where(m => EF.Functions.ILike(m.Title, pattern));
        }
        if (genre.HasValue)
        {
            query = query.Where(m => m.Genre == genre.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount == 0)
        {
            return new PagedList<Movie>([], page, pageSize, totalCount);
        }

        var items = await query.OrderByDescending(m => m.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedList<Movie>(items, page, pageSize, totalCount);
    }

    public void Remove(Movie movie)
    {
        dbContext.Movies.Remove(movie);
    }

    public void Update(Movie movie)
    {
        dbContext.Movies.Update(movie);
    }

    public Task<Movie?> GetByIdAsync(MovieId id, CancellationToken cancellationToken = default)
    {
        return dbContext.Movies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }
}
