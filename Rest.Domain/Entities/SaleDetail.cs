using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    public class SaleDetail : AuditTable
    {
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public string CategoryName { get; set; }
        public string NameProduct { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
