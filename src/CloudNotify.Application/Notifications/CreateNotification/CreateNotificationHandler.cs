using CloudNotify.Application.Abstractions.Persistence;
using CloudNotify.Domain.Notification;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Notifications.CreateNotification
{
    public sealed class CreateNotificationHandler
    {
        public static async Task<Guid> Handle(
            CreateNotificationCommand command,
            INotificationRepository repository,
            CancellationToken cancellationToken)
        {
            var notification = Notification.Create(
                command.IdempotencyKey,
                command.TenantId,
                command.Channel,
                command.Recipient,
                command.Subject,
                command.Message,
                command.MaxRetries);

            await repository.AddAsync(
                notification,
                cancellationToken);

            return notification.Id;
        }
    }
}
