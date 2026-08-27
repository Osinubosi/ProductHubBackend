using System;
using System.Collections.Generic;
using System.Text;

namespace ProductHub.Application.Common
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Trader = "User";
        
    }

    public static class Policies
    {
        public const string AdminOnly = nameof(AdminOnly);
        public const string UserOnly = nameof(UserOnly);
    }
}
