using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Exceptions
{
    public sealed class BusinessRuleException : ApplicationExceptionBase
    {
        public BusinessRuleException(string message)
            : base(message, "BUSINESS_RULE_VIOLATION")
        {
        }
    }
}
