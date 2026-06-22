using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Branches", Schema = "rest")]
    public class Branch : AuditTable { public int TenantId { get; set; } public string Name { get; set; } public string Address { get; set; } }
}
