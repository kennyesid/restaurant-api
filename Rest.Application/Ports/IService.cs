using Rest.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Ports
{
    public interface IService<E, T, R> where T : GenericDTO
    {
        Task<T> FindById(long Id);
        Task<E> FindEntityById(long Id);
        Task<IEnumerable<T>> GetAll(string OrderBy = "Id", string? Include = null);
        Task<T> Save(R Dto);
        Task SaveAll(IEnumerable<R> Dtos);
        Task Update(E Entity);
        Task UpdateAll(IEnumerable<E> Entities);
        Task Delete(long Id);
        Task DeleteAll(IEnumerable<long> Ids);
    }
}
