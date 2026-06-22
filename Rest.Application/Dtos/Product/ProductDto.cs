using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Dtos.Product
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        //public int TenantId { get; set; }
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
