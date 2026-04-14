using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Dtos
{
    public abstract class GenericDTO
    {
        public long Id { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
