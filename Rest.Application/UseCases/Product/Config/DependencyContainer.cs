using Microsoft.Extensions.DependencyInjection;
using Rest.Application.Ports.Product.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.UseCases.Product.Config
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddProductUseCaseBuilders(this IServiceCollection Services)
        {
            Services.AddScoped<IGetAllProductInputPort, GetAllProductUseCase>();
            return Services;
        }
    }
}
