using CloudNotify.Domain.Common;
using CloudNotify.Domain.Common.Exceptions;
using CloudNotify.Domain.Notification.Enums;
using CloudNotify.Domain.ValueObjects;
using System;

namespace CloudNotify.Domain.Notification
{
    public sealed class Notification : AggregateRoot<Guid>
    {
        private Notification() : base(Guid.NewGuid())
        {
        }

        public byte[] RowVersion { get; private set; } = null!;

        public string IdempotencyKey { get; private set; } = null!;

        public Guid TenantId { get; private set; } 

        public NotificationChannel Channel { get; private set; } 

        public string Recipient { get; private set; } = null!;

        public string? Subject { get; private set; }

        public string Message { get; private set; } = null!;

        public NotificationStatus Status { get;private set; }

        public int RetryCount { get; private set; }

        public int MaxRetries { get; private set; }

        public DateTimeOffset CreatedAt { get; private set; }

        public DateTimeOffset? SentAt { get; private set; }

        public DateTimeOffset? NextAttemptAt { get; private set; }

        private readonly List<NotificationDeliveryAttempt> _deliveryAttempts = [];

        public IReadOnlyCollection<NotificationDeliveryAttempt> DeliveryAttempts
            => _deliveryAttempts.AsReadOnly();

        public void AddDeliveryAttempt(NotificationDeliveryAttempt attempt)
        {
            ArgumentNullException.ThrowIfNull(attempt);

            if (attempt.NotificationId != Id)
            {
                throw new DomainRuleViolationException(
                    "Delivery attempt belongs to another notification.");
            }

            if (Status != NotificationStatus.Processing)
            {
                throw new DomainRuleViolationException(
                    "Delivery attempts can only be added while processing.");
            }

            var expectedAttemptNumber = _deliveryAttempts.Count + 1;

            if (attempt.AttemptNumber != expectedAttemptNumber)
            {
                throw new DomainRuleViolationException(
                    $"Expected attempt number {expectedAttemptNumber}.");
            }

            _deliveryAttempts.Add(attempt);
        }

        private Notification(
            string idempotencyKey,
        Guid tenantId,
        NotificationChannel channel,
        string recipient,
        string? subject,
        string message,
        int maxRetries)
        : base(Guid.NewGuid())
        {
            IdempotencyKey = idempotencyKey;
            TenantId = tenantId;
            Channel = channel;
            Recipient = recipient;
            Subject = subject;
            Message = message;
            MaxRetries = maxRetries;

            Status = NotificationStatus.Pending;
            RetryCount = 0;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public static Notification Create(
            string idempotencyKey,
            Guid tenantId,
            NotificationChannel channel,
            string recipient,
            string? subject,
            string message,
            int maxRetries = 5)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                throw new DomainRuleViolationException(
                    "Idempotency key cannot be empty.");
            }

            if (idempotencyKey.Trim().Length > 200)
            {
                throw new DomainRuleViolationException(
                    "Idempotency key cannot exceed 200 characters.");
            }

            if (tenantId == Guid.Empty)
                throw new DomainRuleViolationException(
                    "Tenant ID cannot be empty.");

            if (string.IsNullOrWhiteSpace(recipient))
                throw new DomainRuleViolationException(
                    "Recipient cannot be empty.");

            if (!Enum.IsDefined(channel))
                throw new DomainRuleViolationException(
                    "Invalid notification channel.");

            if (string.IsNullOrWhiteSpace(message))
                throw new DomainRuleViolationException(
                    "Message cannot be empty.");

            if (maxRetries < 0)
                throw new DomainRuleViolationException(
                    "Maximum retries cannot be negative.");

            if (channel == NotificationChannel.Email &&
                string.IsNullOrWhiteSpace(subject))
            {
                throw new DomainRuleViolationException(
                    "Email notifications require a subject.");
            }

            var normalizedRecipient = channel switch
            {
                NotificationChannel.Email =>
                    EmailAddress.Create(recipient).Value,

                NotificationChannel.Sms =>
                    PhoneNumber.Create(recipient).Value,

                NotificationChannel.Push =>
                    PushDeviceToken.Create(recipient).Value,

                _ => throw new ArgumentException(
                    "Unsupported notification channel.")
            };

            idempotencyKey = idempotencyKey.Trim();

            return new Notification(
                idempotencyKey,
                tenantId,
                channel,
                normalizedRecipient,
                subject?.Trim(),
                message.Trim(),
                maxRetries);
        }

        public void MarkAsProcessing()
        {
            if (Status != NotificationStatus.Pending &&
                Status != NotificationStatus.RetryScheduled)
            {
                throw new DomainRuleViolationException(
                    "Notification cannot enter processing from its current state.");
            }

            Status = NotificationStatus.Processing;
            NextAttemptAt = null;
        }

        public void MarkAsSent()
        {
            if (Status != NotificationStatus.Processing)
            {
                throw new DomainRuleViolationException(
                    "Only a processing notification can be marked as sent.");
            }

            Status = NotificationStatus.Sent;
            SentAt = DateTimeOffset.UtcNow;
            NextAttemptAt = null;
        }

        public void ScheduleRetry(DateTimeOffset currentTime)
        {
            if (Status != NotificationStatus.Processing)
            {
                throw new DomainRuleViolationException(
                    "Only a processing notification can be scheduled for retry.");
            }

            if (RetryCount >= MaxRetries)
            {
                Status = NotificationStatus.Failed;
                NextAttemptAt = null;
                return;
            }

            RetryCount++;

            var delaySeconds = 30 * Math.Pow(2, RetryCount - 1);

            NextAttemptAt = currentTime.AddSeconds(delaySeconds);

            Status = NotificationStatus.RetryScheduled;
        }

        public void MarkAsFailed()
        {
            if (Status != NotificationStatus.Processing)
            {
                throw new DomainRuleViolationException(
                    "Only a processing notification can be marked as failed.");
            }

            Status = NotificationStatus.Failed;
            NextAttemptAt = null;
        }
    }
}
