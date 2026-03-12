using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Exceptions
{
    public class ExistingException : Exception
    {
        public ExistingException(string message): base(message) { }
    }
}
