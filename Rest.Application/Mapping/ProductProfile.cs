using AutoMapper;
using Rest.Application.Dtos.Product;
using Rest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Mapping
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // Crea el mapa entre la entidad de base de datos y el objeto que envías a la API
            CreateMap<Product, ProductDto>()
                .ReverseMap(); // Permite mapear en ambas direcciones si es necesario

            // Si tienes otros mapeos como Categories o Sales, agrégalos aquí
        }
    }
}
