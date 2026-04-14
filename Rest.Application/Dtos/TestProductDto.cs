using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Dtos
{
    public class TestProductDto : GenericDTO
    {
        public int CategoryId { get; set; }
        public int? PromotionId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool? isPromotion { get; set; }
    }
}
