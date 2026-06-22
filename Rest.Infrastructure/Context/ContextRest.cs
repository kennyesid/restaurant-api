using Microsoft.EntityFrameworkCore;
using Rest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Infrastructure.Context
{
    public class ContextRest : DbContext
    {
        public ContextRest(DbContextOptions<ContextRest> Options) : base(Options)
        {

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<TestProduct> TestProducts { get; set; }
        public DbSet<Audit> Audit { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Opcional: Si quieres configurar algo específico del modelo, 
            // como índices únicos o relaciones, lo harías aquí.
            // Ej: modelBuilder.Entity<TestProduct>().HasIndex(x => x.Name);
        }
    }
}
