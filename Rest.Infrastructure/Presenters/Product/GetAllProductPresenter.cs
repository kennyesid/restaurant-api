using Rest.Application.Dtos;
using Rest.Application.Dtos.Product;
using Rest.Application.Ports.Product.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Infrastructure.Presenters.Product
{
    public class GetAllProductPresenter : IGetAllProductOutputPort
    {
        public RespuestaGenericaDto<IEnumerable<ProductDto>> Content { get; private set; }

        public Task Handle(RespuestaGenericaDto<IEnumerable<ProductDto>> OutPut)
        {
            Content = OutPut;
            return Task.CompletedTask;
        }
    }
}
