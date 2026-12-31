using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Contracts.Notifications
{
    public sealed record CreateNotificationRequest(
    int Channel,
    string Recipient,
    string? Subject,
    string Message,
    string IdempotencyKey);
}
