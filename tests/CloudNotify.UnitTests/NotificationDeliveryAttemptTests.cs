using CloudNotify.Domain.Notification;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.UnitTests
{
    public class NotificationDeliveryAttemptTests
    {
        [Fact]
        public void Create_WithValidData_ShouldCreateAttempt()
        {
            var notificationId = Guid.NewGuid();
            var startedAt = DateTimeOffset.UtcNow;

            var attempt = NotificationDeliveryAttempt.Create(
                notificationId,
                1,
                "SendGrid",
                startedAt);

            Assert.Equal(notificationId, attempt.NotificationId);
            Assert.Equal(1, attempt.AttemptNumber);
            Assert.Equal("SendGrid", attempt.Provider);
            Assert.Equal(startedAt, attempt.StartedAt);
            Assert.Null(attempt.CompletedAt);
            Assert.False(attempt.IsSuccessful);
        }

        [Fact]
        public void MarkAsSuccessful_ShouldCompleteAttempt()
        {
            var attempt = CreateAttempt();
            var completedAt = DateTimeOffset.UtcNow;

            attempt.MarkAsSuccessful(completedAt);

            Assert.True(attempt.IsSuccessful);
            Assert.Equal(completedAt, attempt.CompletedAt);
            Assert.Null(attempt.FailureReason);
        }

        [Fact]
        public void MarkAsFailed_ShouldRecordFailure()
        {
            var attempt = CreateAttempt();
            var completedAt = DateTimeOffset.UtcNow;

            attempt.MarkAsFailed("Connection timeout", completedAt);

            Assert.False(attempt.IsSuccessful);
            Assert.Equal(completedAt, attempt.CompletedAt);
            Assert.Equal("Connection timeout", attempt.FailureReason);
        }

        [Fact]
        public void MarkAsSuccessful_WhenAlreadyCompleted_ShouldThrow()
        {
            var attempt = CreateAttempt();
            attempt.MarkAsSuccessful(DateTimeOffset.UtcNow);

            Assert.Throws<InvalidOperationException>(
                () => attempt.MarkAsSuccessful(DateTimeOffset.UtcNow));
        }

        private static NotificationDeliveryAttempt CreateAttempt()
        {
            return NotificationDeliveryAttempt.Create(
                Guid.NewGuid(),
                1,
                "SendGrid",
                DateTimeOffset.UtcNow);
        }
    }
}
