using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using MovieAsap.Domain.Movies;

namespace MovieAsap.Infrastructure.Persistence.Configurations;

internal sealed class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("movies");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasConversion(
            id => id.Value,
            value => new MovieId(value)).ValueGeneratedNever();

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(Movie.MaxTitleLength);

        builder.Property(m => m.Description)
            .IsRequired()
            .HasMaxLength(Movie.MaxDescriptionLength);

        builder.Property(m => m.ReleaseYear).IsRequired();
        builder.Property(m => m.DurationInMinutes).IsRequired();

         builder.Property(m => m.Genre)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(m => m.CreatedAtUtc).IsRequired();
        builder.Property(m => m.UpdatedAtUtc).IsRequired();

        // Domain events are in-memory only—never create a DB column for them
        builder.Ignore(m => m.DomainEvents);

        // Enforce uniqueness at the DB level too (prevents race conditions!)
        builder.HasIndex(m => new { m.Title, m.ReleaseYear }).IsUnique();

    }
}
