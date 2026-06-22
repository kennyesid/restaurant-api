using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Permissions", Schema = "rest")]
    public class Permission : AuditTable { public string Module { get; set; } public string Action { get; set; } public string? Description { get; set; } }
}
