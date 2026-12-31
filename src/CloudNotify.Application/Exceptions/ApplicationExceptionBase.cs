using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Exceptions
{
    public abstract class ApplicationExceptionBase : Exception
    {
        protected ApplicationExceptionBase(
            string message,
            string errorCode,
            Exception? innerException = null)
            : base(message)
        {
            ErrorCode = errorCode;
        }

        public string ErrorCode { get; }
    }
}
