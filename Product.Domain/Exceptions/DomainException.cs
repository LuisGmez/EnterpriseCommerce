using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Product.Domain.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string mesREMOVED_USERge): base(mesREMOVED_USERge) { }
    }
}
