using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class ExceedException: Exception
    {
        public ExceedException(string message) : base(message)
        {
        }   
    }
}
