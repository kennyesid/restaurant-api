using Rest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Repositories
{
    public interface IAuditRepository
    {
        Task<Audit> Save(Audit audit);
    }
}
