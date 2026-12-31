using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Domain.Notification.Enums
{
    public enum NotificationStatus
    {
        Pending = 1,
        Processing = 2,
        Sent = 3,
        RetryScheduled = 4,
        Failed = 5
    }
}
