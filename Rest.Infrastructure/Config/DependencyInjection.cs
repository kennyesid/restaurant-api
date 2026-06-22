using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rest.Domain.Repositories;
using Rest.Infrastructure.Context;
using Rest.Infrastructure.Repositories;

namespace Rest.Infrastructure.Config
{
    //public static class DependencyInjection
    //{
    //    public static IServiceCollection AddRepositoryBuilders(this IServiceCollection services, IConfiguration config)
    //    {
    //        services.AddDbContext<ContextRest>(options =>
    //        {
    //            options.UseSqlServer(config["ContextRest"], op =>
    //            {
    //                op.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(60), null);
    //            });
    //        });
    //        services.AddScoped<IAuditRepository, AuditRepository>();
    //        services.AddScoped<ITestProductRepository, TestProductRepository>();
    //        return services;
    //    }
    //}
}
