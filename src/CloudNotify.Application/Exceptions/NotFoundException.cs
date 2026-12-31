using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Exceptions
{
    public sealed class NotFoundException : ApplicationExceptionBase
    {
        public NotFoundException(string message)
            : base(message, "RESOURCE_NOT_FOUND")
        {
        }
    }
}
