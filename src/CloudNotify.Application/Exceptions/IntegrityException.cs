using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Exceptions
{
    public sealed class IntegrityException : ApplicationExceptionBase
    {
        public IntegrityException(string message)
            : base(message, "DATA_INTEGRITY_VIOLATION")
        {
        }
    }
}
