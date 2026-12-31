using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Infrastructure.Idempotency.Enums
{
    public enum EnumIdempotencyStatus
    {
        Processing = 1,
        Completed = 2,
        Failed = 3
    }
}
