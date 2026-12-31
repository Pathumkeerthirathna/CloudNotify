using CloudNotify.Domain.Notification;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Abstractions.Persistence
{
    public interface INotificationRepository
    {
        Task AddAsync(
            Notification notification,
            CancellationToken cancellationToken = default);
    }
}
