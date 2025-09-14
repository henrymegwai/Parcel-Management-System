using MediatR;

namespace Parca.Application.Interfaces
{
    public interface ICommand<out TResponse> : IRequest<TResponse>;
}
