using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rest.Application.Ports.Product.Input
{
    public interface IGetAllProductInputPort
    {
        Task Handle();
    }
}
