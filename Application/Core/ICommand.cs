using MediatR;

namespace Application.Core
{
    public interface ICommand<TResponse> : IRequest<TResponse> 
    {
    }
}
