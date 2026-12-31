using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MovieAsap.Application.Abstractions.Persistence;
using MovieAsap.Infrastructure.Persistence;
using MovieAsap.Infrastructure.Persistence.Repositories;

namespace MovieAsap.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        
        services.AddDbContext<MovieAsapDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<MovieAsapDbContext>());
        services.AddScoped<IMovieRepository, MovieRepository>();
        return services;
    }
}
