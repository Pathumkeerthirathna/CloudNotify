using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Exceptions
{
    public sealed class ConcurrencyConflictException : ApplicationExceptionBase
    {
        public ConcurrencyConflictException(string message)
            : base(message, "CONCURRENCY_CONFLICT")
        {
        }
    }
}
