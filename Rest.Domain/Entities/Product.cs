using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Products", Schema = "rest")]
    public class Product : AuditTable
    {
        public int CategoryId { get; set; }
        //public int? PromotionId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Legend { get; set; }
        public decimal Price { get; set; }
        public bool IsPromotion { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }
    }
}
