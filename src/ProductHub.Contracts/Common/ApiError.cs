using ProductHub.Contracts.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProductHub.Contracts.Common
{
    public sealed record ApiError(
     string Code,
    string Description)
    {
        public static readonly ApiError None = new(string.Empty, string.Empty);
    }
}
