using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rest.Domain.Repositories;
using Rest.Domain.Repositories.Product;
using Rest.Infrastructure.Context;
using Rest.Infrastructure.Repositories.Product;

namespace Rest.Infrastructure.Repositories.Config
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddRepositoryBuilders(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<ContextRest>(options =>
            {
                options.UseSqlServer(config["ContextRest"], op =>
                {
                    op.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(60), null);
                });
            });
            services.AddScoped<IAuditRepository, AuditRepository>();
            services.AddScoped<ITestProductRepository, TestProductRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }
    }
}
