using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Idempotency
{
    public sealed record IdempotencyRequest(
    Guid TenantId,
    string Operation,
    string IdempotencyKey,
    string RequestHash);
}
