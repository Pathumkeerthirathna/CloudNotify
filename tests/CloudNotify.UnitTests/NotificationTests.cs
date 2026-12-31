using CloudNotify.Domain.Notification;
using CloudNotify.Domain.Notification.Enums;
using System;

namespace CloudNotify.UnitTests
{
    public class NotificationTests
    {

        private static Notification CreateNotification(
        int maxRetries = 5)
        {
            return Notification.Create(
                "",
                Guid.NewGuid(),
                NotificationChannel.Email,
                "student@example.com",
                "Enrollment successful",
                "Your enrollment was successful.",
                maxRetries);
        }

        // -----------------------------
        // Creation tests
        // -----------------------------

        [Fact]
        public void Create_ShouldCreatePendingNotification()
        {
            // Arrange
            var tenantId = Guid.NewGuid();

            // Act
            var notification = Notification.Create(
                "",
                tenantId,
                NotificationChannel.Email,
                "student@example.com",
                "Enrollment successful",
                "Your enrollment was successful.");

            // Assert
            Assert.NotEqual(Guid.Empty, notification.Id);
            Assert.Equal(tenantId, notification.TenantId);
            Assert.Equal(NotificationChannel.Email, notification.Channel);
            Assert.Equal("student@example.com", notification.Recipient);
            Assert.Equal("Enrollment successful", notification.Subject);
            Assert.Equal("Your enrollment was successful.", notification.Message);
            Assert.Equal(NotificationStatus.Pending, notification.Status);
            Assert.Equal(0, notification.RetryCount);
            Assert.Equal(5, notification.MaxRetries);
            Assert.Null(notification.SentAt);
        }

        [Theory]
        [InlineData(NotificationChannel.Email, "student@example.com")]
        [InlineData(NotificationChannel.Sms, "+94771234567")]
        [InlineData(NotificationChannel.Push, "valid-device-token-123")]
        public void Create_ShouldAcceptValidRecipient(
            NotificationChannel channel,
            string recipient)
        {
            // Act
            var notification = Notification.Create(
                "",
                Guid.NewGuid(),
                channel,
                recipient,
                channel == NotificationChannel.Email ? "Test subject" : null,
                "Test message");

            // Assert
            Assert.Equal(recipient, notification.Recipient);
            Assert.Equal(channel, notification.Channel);
        }

        // -----------------------------
        // Validation tests
        // -----------------------------

        [Fact]
        public void Create_ShouldRejectEmptyTenantId()
        {
            Assert.Throws<ArgumentException>(() =>
                Notification.Create(
                    "",
                    Guid.Empty,
                    NotificationChannel.Email,
                    "student@example.com",
                    "Subject",
                    "Message"));
        }

        [Fact]
        public void Create_ShouldRejectEmptyRecipient()
        {
            Assert.Throws<ArgumentException>(() =>
                Notification.Create(
                    "",
                    Guid.NewGuid(),
                    NotificationChannel.Email,
                    "",
                    "Subject",
                    "Message"));
        }

        [Theory]
        [InlineData(NotificationChannel.Email, "invalid-email")]
        [InlineData(NotificationChannel.Sms, "0771234567")]
        [InlineData(NotificationChannel.Push, "")]
        public void Create_ShouldRejectInvalidRecipient(
            NotificationChannel channel,
            string recipient)
        {
            Assert.Throws<ArgumentException>(() =>
                Notification.Create(
                    "",
                    Guid.NewGuid(),
                    channel,
                    recipient,
                    channel == NotificationChannel.Email ? "Subject" : null,
                    "Message"));
        }

        [Fact]
        public void Create_ShouldRejectEmptyMessage()
        {
            Assert.Throws<ArgumentException>(() =>
                Notification.Create(
                    "",
                    Guid.NewGuid(),
                    NotificationChannel.Email,
                    "student@example.com",
                    "Subject",
                    ""));
        }

        [Fact]
        public void Create_ShouldRequireSubjectForEmail()
        {
            Assert.Throws<ArgumentException>(() =>
                Notification.Create(
                    "",
                    Guid.NewGuid(),
                    NotificationChannel.Email,
                    "student@example.com",
                    null,
                    "Message"));
        }

        [Fact]
        public void Create_ShouldRejectNegativeMaxRetries()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                Notification.Create(
                    "",
                    Guid.NewGuid(),
                    NotificationChannel.Email,
                    "student@example.com",
                    "Subject",
                    "Message",
                    -1));
        }

        [Fact]
        public void Create_ShouldRejectUndefinedChannel()
        {
            Assert.Throws<ArgumentException>(() =>
                Notification.Create(
                    "",
                    Guid.NewGuid(),
                    (NotificationChannel)999,
                    "student@example.com",
                    "Subject",
                    "Message"));
        }

        // -----------------------------
        // Processing tests
        // -----------------------------

        [Fact]
        public void MarkAsProcessing_ShouldChangePendingToProcessing()
        {
            var notification = CreateNotification();

            notification.MarkAsProcessing();

            Assert.Equal(
                NotificationStatus.Processing,
                notification.Status);
        }

        [Fact]
        public void MarkAsProcessing_ShouldRejectAlreadyProcessingNotification()
        {
            var notification = CreateNotification();

            notification.MarkAsProcessing();

            Assert.Throws<InvalidOperationException>(
                () => notification.MarkAsProcessing());
        }

        // -----------------------------
        // Sent tests
        // -----------------------------

        [Fact]
        public void MarkAsSent_ShouldChangeStatusAndSetSentAt()
        {
            var notification = CreateNotification();

            notification.MarkAsProcessing();
            notification.MarkAsSent();

            Assert.Equal(NotificationStatus.Sent, notification.Status);
            Assert.NotNull(notification.SentAt);
        }

        [Fact]
        public void MarkAsSent_ShouldRejectPendingNotification()
        {
            var notification = CreateNotification();

            Assert.Throws<InvalidOperationException>(
                () => notification.MarkAsSent());
        }

        // -----------------------------
        // Retry tests
        // -----------------------------

        [Fact]
        public void ScheduleRetry_ShouldIncrementRetryCount()
        {
            var notification = CreateNotification(maxRetries: 5);

            notification.MarkAsProcessing();
            notification.ScheduleRetry(DateTimeOffset.UtcNow);

            Assert.Equal(1, notification.RetryCount);
            Assert.Equal(
                NotificationStatus.RetryScheduled,
                notification.Status);
        }

        [Fact]
        public void ScheduleRetry_ShouldAllowProcessingAgain()
        {
            var notification = CreateNotification(maxRetries: 5);

            notification.MarkAsProcessing();
            notification.ScheduleRetry(DateTimeOffset.UtcNow);

            notification.MarkAsProcessing();

            Assert.Equal(
                NotificationStatus.Processing,
                notification.Status);
        }

        [Fact]
        public void ScheduleRetry_ShouldMarkFailedWhenLimitReached()
        {
            var notification = CreateNotification(maxRetries: 1);

            notification.MarkAsProcessing();
            notification.ScheduleRetry(DateTimeOffset.UtcNow);

            notification.MarkAsProcessing();
            notification.ScheduleRetry(DateTimeOffset.UtcNow);

            Assert.Equal(1, notification.RetryCount);
            Assert.Equal(NotificationStatus.Failed, notification.Status);
        }

        [Fact]
        public void ScheduleRetry_ShouldRejectNonProcessingNotification()
        {
            var notification = CreateNotification();

            Assert.Throws<InvalidOperationException>(
                () => notification.ScheduleRetry(DateTimeOffset.UtcNow));
        }

        // -----------------------------
        // Failure tests
        // -----------------------------

        [Fact]
        public void MarkAsFailed_ShouldChangeProcessingToFailed()
        {
            var notification = CreateNotification();

            notification.MarkAsProcessing();
            notification.MarkAsFailed();

            Assert.Equal(NotificationStatus.Failed, notification.Status);
        }

        [Fact]
        public void MarkAsFailed_ShouldRejectPendingNotification()
        {
            var notification = CreateNotification();

            Assert.Throws<InvalidOperationException>(
                () => notification.MarkAsFailed());
        }





        [Fact]
        public void ScheduleRetry_FirstRetry_ShouldScheduleAfter30Seconds()
        {
            // Arrange
            var notification = CreateNotification(maxRetries: 5);
            var currentTime = DateTimeOffset.UtcNow;

            notification.MarkAsProcessing();

            // Act
            notification.ScheduleRetry(currentTime);

            // Assert
            Assert.Equal(NotificationStatus.RetryScheduled, notification.Status);
            Assert.Equal(1, notification.RetryCount);
            Assert.Equal(currentTime.AddSeconds(30), notification.NextAttemptAt);
        }

        [Fact]
        public void ScheduleRetry_SecondRetry_ShouldScheduleAfter60Seconds()
        {
            // Arrange
            var notification = CreateNotification(maxRetries: 5);
            var currentTime = DateTimeOffset.UtcNow;

            notification.MarkAsProcessing();
            notification.ScheduleRetry(currentTime);

            notification.MarkAsProcessing();

            // Act
            notification.ScheduleRetry(currentTime);

            // Assert
            Assert.Equal(2, notification.RetryCount);
            Assert.Equal(currentTime.AddSeconds(60), notification.NextAttemptAt);
        }

        [Fact]
        public void ScheduleRetry_WhenMaxRetriesReached_ShouldMarkAsFailed()
        {
            // Arrange
            var notification = CreateNotification(maxRetries: 1);
            var currentTime = DateTimeOffset.UtcNow;

            notification.MarkAsProcessing();
            notification.ScheduleRetry(currentTime);

            notification.MarkAsProcessing();

            // Act
            notification.ScheduleRetry(currentTime);

            // Assert
            Assert.Equal(NotificationStatus.Failed, notification.Status);
            Assert.Equal(1, notification.RetryCount);
            Assert.Null(notification.NextAttemptAt);
        }

    }
}
