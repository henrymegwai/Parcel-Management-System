using MediatR;

namespace Parca.Application.Interfaces
{
    public interface IQuery<out TResponse> : IRequest<TResponse> where TResponse : notnull
    {
    }
}
