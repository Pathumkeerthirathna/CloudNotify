using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Idempotency
{
    public interface IIdempotencyService
    {
        Task<IdempotencyResult> BeginAsync(
            IdempotencyRequest request,
            CancellationToken cancellationToken = default);

        Task CompleteAsync(
            IdempotencyRequest request,
            Guid resourceId,
            CancellationToken cancellationToken = default);
    }
}
