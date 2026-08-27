using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Common.Enums
{
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden,
        Failure
    }
}
