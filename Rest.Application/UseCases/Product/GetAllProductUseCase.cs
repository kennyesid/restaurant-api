using AutoMapper;
using Rest.Application.Dtos;
using Rest.Application.Dtos.Product;
using Rest.Application.Ports.Product.Input;
using Rest.Application.Ports.Product.Output;
using Rest.Domain.Repositories.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.UseCases.Product
{
    public class GetAllProductUseCase : IGetAllProductInputPort
    {
        private readonly IMapper Mapper;
        private readonly IGetAllProductOutputPort OutputPort;
        private readonly IProductRepository Repository;
        public GetAllProductUseCase(IMapper Mapper
            ,IGetAllProductOutputPort OutputPort
            ,IProductRepository Repository) 
        { 
            this.Mapper = Mapper;
            this.OutputPort = OutputPort;
            this.Repository = Repository;
        }
        public async Task Handle()
        {
            var respuesta = await Repository.GetAllProducts();
            var resultado = Mapper.Map<List<ProductDto>>(respuesta);
            await OutputPort.Handle(RespuestaGenericaDto<IEnumerable<ProductDto>>.Exitoso(resultado));
        }
    }
}
