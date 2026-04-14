using AutoMapper;
using Rest.Application.Dtos;
using Rest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Mapping
{
    public class TestProductProfile : Profile
    {
        public TestProductProfile()
        {
            // Aquí defines el mapa específico para esta tabla
            CreateMap<TestProduct, TestProductDto>().ReverseMap();

            // Si necesitas mapas adicionales para esta tabla (ej. crear producto), los agregas aquí:
            // CreateMap<CreateTestProductDto, TestProduct>();
        }
    }
}
