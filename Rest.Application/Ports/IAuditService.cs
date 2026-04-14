using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Ports
{
    public interface IAuditService
    {
        Task Save(string Action, string TableName, string Detail, long RecordId, Object CurrentChange);
    }
}
