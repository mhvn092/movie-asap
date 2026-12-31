using Microsoft.EntityFrameworkCore;
using MovieAsap.Application.Abstractions.Persistence;
using MovieAsap.Domain.Movies;

namespace MovieAsap.Infrastructure.Persistence;

public sealed class MovieAsapDbContext(DbContextOptions<MovieAsapDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MovieAsapDbContext).Assembly);
    }
}
