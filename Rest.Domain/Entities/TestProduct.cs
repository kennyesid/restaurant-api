using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Rest.Domain.Entities
{
    [Table("TestProducts", Schema = "rest")]
    public class TestProduct : AuditTable
    {
        public int CategoryId { get; set; }
        public int? PromotionId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Price { get; set; }
        public bool? isPromotion { get; set; }
    }
}
