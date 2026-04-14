using Rest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Repositories
{
    public interface ITestProductRepository : IRepository<TestProduct>
    {
        Task<TestProduct?> FindByNameProduct(long TId, int Nivel);
    }
}
