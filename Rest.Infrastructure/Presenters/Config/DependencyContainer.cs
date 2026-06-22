using Microsoft.Extensions.DependencyInjection;
using Rest.Infrastructure.Presenters.Product.Config;
namespace Rest.Infrastructure.Presenters.Config
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddPresenterBuilders(this IServiceCollection Services)
        {
            Services.AddProductPresenterBuilders();
            return Services;
        }
    }
}
