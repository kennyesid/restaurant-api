using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Dtos
{
    public class UserInfoDTO
    {
        public long User { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public IEnumerable<string> Role { get; set; }
        public string Exp { get; set; }
    }
}
