using MovieAsap.Domain.Common;

namespace MovieAsap.Domain.Movies;

public sealed record MovieCreatedDomainEvent(
    MovieId MovieId,
    DateTime OccurredOnUtc) : IDomainEvent;

