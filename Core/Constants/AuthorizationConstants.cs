using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Constants
{
    public class AuthorizationConstants
    {
        // TODO: Don't use this in production
        public const string DEFAULT_PASSWORD = "Admin@123";
        // TODO: Change this to an environment variable
        public const string JWT_SECRET_KEY = "SecretKeyOfDoomThatMustBeAMinimumNumberOfBytesSpring1907";
    }
}
