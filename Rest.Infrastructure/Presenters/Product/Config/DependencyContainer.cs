using Microsoft.Extensions.DependencyInjection;
using Rest.Application.Ports.Product.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Infrastructure.Presenters.Product.Config
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddProductPresenterBuilders(this IServiceCollection Services)
        {
            Services.AddScoped<IGetAllProductOutputPort, GetAllProductPresenter>();
            return Services;
        }
    }
}
