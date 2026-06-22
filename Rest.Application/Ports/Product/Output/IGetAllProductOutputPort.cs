using Rest.Application.Dtos;
using Rest.Application.Dtos.Product;
using Rest.Application.Ports.Generic;

namespace Rest.Application.Ports.Product.Output
{
    public interface IGetAllProductOutputPort : IPresenter<RespuestaGenericaDto<IEnumerable<ProductDto>>>
    {
        Task Handle(RespuestaGenericaDto<IEnumerable<ProductDto>> OutPut);
    }
}
