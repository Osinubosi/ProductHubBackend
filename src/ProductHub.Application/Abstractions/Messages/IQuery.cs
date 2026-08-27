using MediatR;
using ProductHub.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Abstractions.Messages
{
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>
    {
    }
}
