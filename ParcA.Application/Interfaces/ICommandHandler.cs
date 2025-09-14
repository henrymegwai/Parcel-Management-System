using FluentResults;
using MediatR;

namespace Parca.Application.Interfaces
{
    public interface ICommandHandler<in TCommand> :
        ICommandHandler<TCommand, Result> where TCommand : ICommand<Result> { }

    public interface ICommandHandler<in TCommand, TResponse>
        : IRequestHandler<TCommand, TResponse> where TCommand : ICommand<TResponse> where TResponse: notnull
    {
    }
}
