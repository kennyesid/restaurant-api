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
    public class AuditRepository : IAuditRepository
    {
        private readonly ContextRest _context;

        public AuditRepository(ContextRest _context)
        {
            this._context = _context;
        }

        public async Task<Audit> Save(Audit audit)
        {
            _context.Audit.Add(audit);
            await _context.SaveChangesAsync();
            return audit;
        }
    }
}
