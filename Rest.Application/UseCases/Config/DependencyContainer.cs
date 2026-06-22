using Microsoft.Extensions.DependencyInjection;
using Rest.Application.UseCases.Product.Config;

namespace Rest.Application.UseCases.Config
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddUseCaseBuilders(this IServiceCollection Services)
        {
            Services.AddProductUseCaseBuilders();
            return Services;
        }
    }
}
