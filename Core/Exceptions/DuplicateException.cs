using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Exceptions
{
    public class DuplicateException : Exception
    {
        public DuplicateException(string message): base(message) { }
    }
}
