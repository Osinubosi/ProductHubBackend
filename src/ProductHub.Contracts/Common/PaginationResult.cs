using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Common
{
    public sealed record PaginationResult<T>(
    IReadOnlyList<T> Items,
    int PageNumber,
    int PageSize,
    int TotalCount);
}
