using MovieAsap.Application.Common;

namespace MovieAsap.Application.Abstractions.Messaging;

public interface ICommandHandler<in TCommand,TResponse> {
    Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
} 

public interface ICommandHandler<in TCommand> {
    Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
