using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Domain.Entities
{
    [Table("Audit", Schema = "rest")]
    public class Audit
    {
        public Audit(string action, string tableName, string? detail, long recordId, string? currentChange)
        {
            Action = action;
            TableName = tableName;
            Detail = detail;
            RecordId = recordId;
            CurrentChange = currentChange;
        }

        [Key]
        public long Id { get; set; }
        public string UserKey { get; set; }
        public string Action { get; set; } // CREATE, UPDATE o DELETE
        public string TableName { get; set; }
        public string? Detail { get; set; }
        public long RecordId { get; set; }
        public DateTime ChangeDate { get; set; } = DateTime.Now;
        public string? CurrentChange { get; set; }
    }
}
