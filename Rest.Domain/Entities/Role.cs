using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Roles", Schema = "rest")]
    public class Role : AuditTable
    {
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
