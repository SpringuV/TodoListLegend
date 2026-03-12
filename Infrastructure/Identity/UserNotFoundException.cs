using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Identity
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string userName) : base($"No user found with username: {userName}")
        {
        }
    }
}
