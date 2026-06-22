using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Recipes", Schema = "rest")]
    public class Recipe : AuditTable
    {
        public int ProductId { get; set; }
        public int IngredientId { get; set; }
        public decimal QuantityRequired { get; set; }
    }
}
