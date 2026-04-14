using Microsoft.Extensions.DependencyInjection;
using Rest.Application.Ports;
using Rest.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Config
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationBuilders(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DependencyInjection));
            services.AddScoped<IAuditService, AuditServiceImpl>();
            services.AddScoped<ITestProductService, TestProductServiceImpl>();
            return services;
        }
    }
}
