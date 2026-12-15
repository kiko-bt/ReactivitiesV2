using MediatR;

namespace Application.Core
{
    public interface IQuery<TResponse> : IRequest<TResponse>
    {
    }
}
