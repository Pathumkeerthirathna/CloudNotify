using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Idempotency
{

    public enum IdempotencyResultStatus
    {
        Started = 1,
        Completed = 2,
        InProgress = 3,
        KeyReusedWithDifferentRequest = 4,
        Failed = 5
    }

    public sealed record IdempotencyResult(
        IdempotencyResultStatus Status,
        Guid? ResourceId = null);
}
