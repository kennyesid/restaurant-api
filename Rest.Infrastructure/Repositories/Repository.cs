using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Rest.Domain.Entities;
using Rest.Domain.Repositories;
using Rest.Infrastructure.Context;
using System.Linq.Dynamic.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Infrastructure.Repositories
{
    public abstract class Repository<E> : IRepository<E> where E : AuditTable
    {
        private readonly ContextRest _context;
        protected DbSet<E> Entities => _context.Set<E>();
        public Repository(ContextRest context)
        {
            _context = context;
        }
        public async Task<E?> FindById(long Id)
        {
            return await _context.Set<E>().Where(g => g.Id == Id && g.State == false).FirstOrDefaultAsync();
        }

        public IQueryable<E> GetAll(string OrderBy = "Id", string? Include = null)
        {
            IQueryable<E> collection = _context.Set<E>().Where(g => g.State == false);

            // Si OrderBy es nulo o vacío, forzamos "Id"
            if (string.IsNullOrWhiteSpace(OrderBy))
            {
                OrderBy = "Id";
            }

            // Ahora estamos seguros de que OrderBy tiene contenido
            collection = collection.OrderBy(OrderBy);

            if (Include != null)
            {
                return collection.Include(Include);
            }

            return collection;

            //IQueryable<E> collection = _context.Set<E>().Where(g => g.State == false);

            //if (Include != null)
            //{
            //    return collection.OrderBy(OrderBy).Include(Include);
            //}
            //return collection.OrderBy(OrderBy);
            //return null;
        }

        public async Task<E> Save(E Body)
        {
            EntityEntry<E> saveValue = await _context.Set<E>().AddAsync(Body);
            await _context.SaveChangesAsync();
            return saveValue.Entity;
        }

        public async Task SaveAll(IEnumerable<E> Body)
        {
            _context.Set<E>().AddRange(Body);
            await _context.SaveChangesAsync();
        }

        public async Task Update(E Body)
        {
            _context.Set<E>().Update(Body);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAll(IEnumerable<E> Body)
        {
            _context.Set<E>().UpdateRange(Body);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Delete(E Body)
        {
            if (Body is null)
            {
                return false;
            }
            Body.State = true;
            Body.UpdatedAt = DateTime.Now;
            _context.Set<E>().Update(Body);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
