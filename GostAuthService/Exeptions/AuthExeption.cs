using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GostAuthService.Exeptions
{
    public class AuthException : Exception
    {
        public AuthException(string message, Exception inner = null)
            : base(message, inner) { }
    }
}