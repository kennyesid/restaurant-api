using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Ingredients", Schema = "rest")]
    public class Ingredient : AuditTable
    {
        public int IngredientCategoryId { get; set; }
        public string Name { get; set; }
        public string UnitType { get; set; }
        public decimal CurrentStock { get; set; }
    }
}
