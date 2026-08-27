using MediatR;
using ProductHub.Contracts.Common;


namespace ProductHub.Application.Abstractions.Messages
{
    public interface ICommand : IRequest<Result>
    {
    }

    public interface ICommand<TResponse> : IRequest<Result<TResponse>>
    {
    }
}
