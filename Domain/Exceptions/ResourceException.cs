using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class ResourceException : Exception
    {
        public ResourceException(string message) : base(message)
        {
        }

        public ResourceException(string message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
