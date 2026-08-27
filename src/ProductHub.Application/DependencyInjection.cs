using Microsoft.Extensions.DependencyInjection;
using ProductHub.Application.Abstractions.Products;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ProductHub.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
       this IServiceCollection services)
        {
            services.AddMediatR(cfg => { cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());});
           

           // services.addva

            return services;
        }
    }
}
