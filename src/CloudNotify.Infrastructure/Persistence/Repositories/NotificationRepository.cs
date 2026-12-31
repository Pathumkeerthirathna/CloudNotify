using CloudNotify.Application.Abstractions.Persistence;
using CloudNotify.Domain.Notification;
using CloudNotify.Infrastructure.Persistence.EF;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Infrastructure.Persistence.Repositories
{
    public sealed class NotificationRepository
    : INotificationRepository
    {
        private readonly CloudNotifyDbContext _dbContext;

        public NotificationRepository(CloudNotifyDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(
            Notification notification,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(notification);

            await _dbContext.Notifications.AddAsync(
                notification,
                cancellationToken);
        }
    }
}
