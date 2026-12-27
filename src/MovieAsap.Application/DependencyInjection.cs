using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MovieAsap.Application.Abstractions.Messaging;
using MovieAsap.Application.Movies;
using MovieAsap.Application.Movies.CreateMovie;
using MovieAsap.Application.Movies.GetMovieById;

namespace MovieAsap.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<ICommandHandler<CreateMovieCommand, MovieResponse>, CreateMovieCommandHandler>();
        services.AddScoped<IQueryHandler<GetMovieByIdQuery, MovieResponse>, GetMovieByIdQueryHandler>();

        return services;
    }
}