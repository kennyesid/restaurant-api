using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Tenants", Schema = "rest")]
    public class Tenant : AuditTable { public string BusinessName { get; set; } public string NIT { get; set; } }
}
