using Microsoft.Extensions.DependencyInjection;
using Rest.Application.Ports;
using Rest.Application.Services;
using Rest.Application.UseCases.Config;

namespace Rest.Application.Config
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationBuilders(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DependencyInjection));
            services.AddUseCaseBuilders();
            services.AddScoped<IAuditService, AuditServiceImpl>();
            services.AddScoped<ITestProductService, TestProductServiceImpl>();
            return services;
        }
    }
}
