using Rest.Application.Dtos;
using Rest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Ports
{
    public interface ITestProductService : IService<TestProduct, TestProductDto, TestProductDto>
    {
        Task Update(long Id, TestProductDto Body);
    }
}
