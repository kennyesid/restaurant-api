using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Categories", Schema = "rest")]
    public class Category : AuditTable { public string Name { get; set; } }
}
