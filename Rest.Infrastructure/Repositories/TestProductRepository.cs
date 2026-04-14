using Rest.Domain.Entities;
using Rest.Domain.Repositories;
using Rest.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Infrastructure.Repositories
{
    public class TestProductRepository : Repository<TestProduct>, ITestProductRepository
    {
        private readonly ContextRest _context;
        public TestProductRepository(ContextRest _context) : base(_context)
        {
            _context = _context;
        }

        public Task<TestProduct?> FindByNameProduct(long TId, int Nivel)
        {
            throw new NotImplementedException();
        }
    }
}
