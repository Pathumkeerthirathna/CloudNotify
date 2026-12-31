using CloudNotify.Domain.Notification;
using CloudNotify.Infrastructure.Common.Exceptions;
using CloudNotify.Infrastructure.Idempotency;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Infrastructure.Persistence.EF
{
    public sealed class CloudNotifyDbContext : DbContext
    {
        public CloudNotifyDbContext(
            DbContextOptions<CloudNotifyDbContext> options)
            : base(options)
        {
        }

        public DbSet<Notification> Notifications => Set<Notification>();

        public DbSet<NotificationDeliveryAttempt> DeliveryAttempts
            => Set<NotificationDeliveryAttempt>();

        public DbSet<IdempotencyRecord> IdempotencyRecords
            => Set<IdempotencyRecord>();

        public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
        {
            try
            {
                return await base.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                var translated = DatabaseExceptionTranslator.TryTranslate(ex);

                if (translated is not null)
                    throw translated;

                throw;
            }
        }

        public override int SaveChanges()
        {
            try
            {
                return base.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                var translated = DatabaseExceptionTranslator.TryTranslate(ex);

                if (translated is not null)
                    throw translated;

                throw;
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(CloudNotifyDbContext).Assembly);
        }
    }
}
