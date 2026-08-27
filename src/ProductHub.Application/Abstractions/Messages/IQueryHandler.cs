using MediatR;
using ProductHub.Contracts.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Abstractions.Messages
{
    public interface IQueryHandler<TQuery, TResponse> :
        IRequestHandler<TQuery, Result<TResponse>> where TQuery : IQuery<TResponse>
    {
    }
}
