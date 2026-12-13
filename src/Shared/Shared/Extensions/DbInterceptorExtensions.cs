using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data.Interceptors;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Extensions
{
    public static class DbInterceptorExtensions
    {
        public static IServiceCollection AddDbInterceptors(this IServiceCollection services)
        {
            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();
            return services;
        }
    }
}
