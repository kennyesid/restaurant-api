using Microsoft.EntityFrameworkCore;
using Rest.Domain.Repositories.Product;
using Rest.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Infrastructure.Repositories.Product
{
    public class ProductRepository : IProductRepository
    {
        private readonly ContextRest _context;
        public ProductRepository(ContextRest DbContext)
        {
            this._context = DbContext;
        }

        public async Task<IEnumerable<Domain.Entities.Product>> GetAllProducts()
        {
            return await _context.Products
            .Where(x => x.State == true) 
            .ToListAsync();
        }
    }
}
