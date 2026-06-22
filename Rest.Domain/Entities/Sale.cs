using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Sales", Schema = "rest")]
    public class Sale : AuditTable
    {
        public int WorkShiftId { get; set; }
        public int BranchId { get; set; }
        public int PaymentTypeId { get; set; }
        public decimal TotalAmount { get; set; }
        public string ClientName { get; set; }
    }
}
