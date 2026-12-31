using CloudNotify.Domain.Notification.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Notifications.CreateNotification
{
    public sealed record CreateNotificationCommand(
        Guid TenantId,
        NotificationChannel Channel,
        string Recipient,
        string? Subject,
        string Message,
        string IdempotencyKey,
        int MaxRetries = 5);
}
