using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Contracts.Common
{
    public static class ResponseCodes
    {
        public const string Success = "00";
        public const string Created = "01";

        public const string ValidationError = "02";

        public const string Unauthorized = "03";

        public const string Forbidden = "100";

        public const string NotFound = "04";

        public const string Conflict = "05";

        public const string InternalServerError = "99";
        public const string BadRequest = "06";
    }
}
