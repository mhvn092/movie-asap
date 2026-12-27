namespace MovieAsap.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
