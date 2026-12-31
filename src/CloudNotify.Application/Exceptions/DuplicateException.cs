using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Exceptions
{
    public sealed class DuplicateException : ApplicationExceptionBase
    {
        public DuplicateException(string message,
                Exception? innerException = null)
            : base(message, "DUPLICATE_RESOURCE")
        {
        }
    }
}
