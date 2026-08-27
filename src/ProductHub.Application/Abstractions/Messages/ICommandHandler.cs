using MediatR;
using ProductHub.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Abstractions.Messages
{
    public interface ICommandHandler<TCommand>
      : IRequestHandler<TCommand, Result>
      where TCommand : ICommand
    {
    }

    public interface ICommandHandler<TCommand, TResponse>
        : IRequestHandler<TCommand, Result<TResponse>>
        where TCommand : ICommand<TResponse>
    {
    }
}
