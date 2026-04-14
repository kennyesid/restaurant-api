using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Repositories
{
    public interface IRepository<E>
    {
        Task<E?> FindById(long Id);
        IQueryable<E> GetAll(string OrderBy = "Id", string? Include = null);
        Task<E> Save(E Body);
        Task SaveAll(IEnumerable<E> Body);
        Task Update(E Body);
        Task UpdateAll(IEnumerable<E> Body);
        Task<bool> Delete(E Body);
    }
}
