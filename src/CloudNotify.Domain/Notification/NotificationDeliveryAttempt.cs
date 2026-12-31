using CloudNotify.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Domain.Notification
{
    public sealed class NotificationDeliveryAttempt : Entity<Guid>
    {
        private NotificationDeliveryAttempt(
            Guid notificationId,
            int attemptNumber,
            string provider,
            DateTimeOffset startedAt)
            : base(Guid.NewGuid())
        {
            NotificationId = notificationId;
            AttemptNumber = attemptNumber;
            Provider = provider;
            StartedAt = startedAt;
            IsSuccessful = false;
        }

        public Guid NotificationId { get; private set; }

        public int AttemptNumber { get; private set; }

        public string Provider { get; private set; }

        public DateTimeOffset StartedAt { get; private set; }

        public DateTimeOffset? CompletedAt { get; private set; }

        public bool IsSuccessful { get; private set; }

        public string? FailureReason { get; private set; }

        public static NotificationDeliveryAttempt Create(
    Guid notificationId,
    int attemptNumber,
    string provider,
    DateTimeOffset startedAt)
        {
            if (notificationId == Guid.Empty)
                throw new ArgumentException("Notification ID cannot be empty.");

            if (attemptNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(attemptNumber));

            if (string.IsNullOrWhiteSpace(provider))
                throw new ArgumentException("Provider cannot be empty.");

            return new NotificationDeliveryAttempt(
                notificationId,
                attemptNumber,
                provider.Trim(),
                startedAt);
        }

        public void MarkAsSuccessful(DateTimeOffset completedAt)
        {
            if (CompletedAt.HasValue)
                throw new InvalidOperationException("Attempt is already completed.");

            CompletedAt = completedAt;
            IsSuccessful = true;
            FailureReason = null;
        }

        public void MarkAsFailed(
            string failureReason,
            DateTimeOffset completedAt)
        {
            if (CompletedAt.HasValue)
                throw new InvalidOperationException("Attempt is already completed.");

            if (string.IsNullOrWhiteSpace(failureReason))
                throw new ArgumentException("Failure reason cannot be empty.");

            CompletedAt = completedAt;
            IsSuccessful = false;
            FailureReason = failureReason.Trim();
        }
    }
}
