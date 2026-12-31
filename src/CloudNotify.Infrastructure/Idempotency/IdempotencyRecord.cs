using CloudNotify.Infrastructure.Idempotency.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Infrastructure.Idempotency
{
    public sealed class IdempotencyRecord
    {
        public Guid Id { get; private set; }

        public Guid TenantId { get; private set; }

        public string Operation { get; private set; } = null!;

        public string IdempotencyKey { get; private set; } = null!;

        public string RequestHash { get; private set; } = null!;

        public EnumIdempotencyStatus Status { get; private set; }

        public Guid? ResourceId { get; private set; }

        public DateTimeOffset CreatedAtUtc { get; private set; }

        public DateTimeOffset? CompletedAtUtc { get; private set; }

        public DateTimeOffset ExpiresAtUtc { get; private set; }

        private IdempotencyRecord()
        {
            // Required by EF Core.
        }

        private IdempotencyRecord(
            Guid tenantId,
            string operation,
            string idempotencyKey,
            string requestHash,
            DateTimeOffset createdAtUtc,
            DateTimeOffset expiresAtUtc)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Operation = operation;
            IdempotencyKey = idempotencyKey;
            RequestHash = requestHash;

            Status = EnumIdempotencyStatus.Processing;

            CreatedAtUtc = createdAtUtc;
            ExpiresAtUtc = expiresAtUtc;
        }

        public static IdempotencyRecord Create(
            Guid tenantId,
            string operation,
            string idempotencyKey,
            string requestHash,
            DateTimeOffset createdAtUtc,
            DateTimeOffset expiresAtUtc)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException(
                    "Tenant ID cannot be empty.",
                    nameof(tenantId));

            if (string.IsNullOrWhiteSpace(operation))
                throw new ArgumentException(
                    "Operation cannot be empty.",
                    nameof(operation));

            if (string.IsNullOrWhiteSpace(idempotencyKey))
                throw new ArgumentException(
                    "Idempotency key cannot be empty.",
                    nameof(idempotencyKey));

            if (idempotencyKey.Length > 200)
                throw new ArgumentException(
                    "Idempotency key cannot exceed 200 characters.",
                    nameof(idempotencyKey));

            if (string.IsNullOrWhiteSpace(requestHash))
                throw new ArgumentException(
                    "Request hash cannot be empty.",
                    nameof(requestHash));

            if (requestHash.Length != 64 ||
                !requestHash.All(Uri.IsHexDigit))
            {
                throw new ArgumentException(
                    "Request hash must be a valid SHA-256 hexadecimal hash.",
                    nameof(requestHash));
            }

            if (expiresAtUtc <= createdAtUtc)
                throw new ArgumentException(
                    "Expiration must be later than creation time.",
                    nameof(expiresAtUtc));

            return new IdempotencyRecord(
                tenantId,
                operation.Trim(),
                idempotencyKey.Trim(),
                requestHash.ToUpperInvariant(),
                createdAtUtc,
                expiresAtUtc);

        }

        public void MarkAsCompleted(Guid resourceId, DateTimeOffset completedAtUtc)
        {
            if (Status != EnumIdempotencyStatus.Processing)
            {
                throw new InvalidOperationException(
                    "Only a processing idempotency record can be completed.");
            }

            if (resourceId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Resource ID cannot be empty.",
                    nameof(resourceId));
            }

            if (completedAtUtc < CreatedAtUtc)
            {
                throw new ArgumentException(
                    "Completion time cannot be earlier than creation time.",
                    nameof(completedAtUtc));
            }

            ResourceId = resourceId;
            CompletedAtUtc = completedAtUtc;
            Status = EnumIdempotencyStatus.Completed;
        }

        public void MarkAsFailed()
        {
            if (Status != EnumIdempotencyStatus.Processing)
            {
                throw new InvalidOperationException(
                    "Only a processing idempotency record can be marked as failed.");
            }

            Status = EnumIdempotencyStatus.Failed;
        }
    }
}
