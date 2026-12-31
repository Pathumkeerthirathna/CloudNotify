using CloudNotify.Domain.Notification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace CloudNotify.Infrastructure.Configurations
{
    public sealed class NotificationConfiguration
    : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("tblNotification");

            // Primary key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            // Idempotency
            builder.Property(x => x.IdempotencyKey)
                .HasMaxLength(200)
                .UseCollation("Latin1_General_100_BIN2")
                .IsRequired();

            builder.HasIndex(x => new
            {
                x.TenantId,
                x.IdempotencyKey
            })
            .IsUnique()
            .HasDatabaseName("UX_Notification_Tenant_IdempotencyKey");

            // Tenant
            builder.Property(x => x.TenantId)
                .IsRequired();

            // Notification channel
            builder.Property(x => x.Channel)
                .HasConversion<int>()
                .IsRequired();

            // Recipient
            builder.Property(x => x.Recipient)
                .HasMaxLength(4096)
                .IsRequired();

            // Subject
            builder.Property(x => x.Subject)
                .HasMaxLength(500)
                .IsRequired(false);

            // Message
            builder.Property(x => x.Message)
                .IsRequired();

            // Status
            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            // Retry information
            builder.Property(x => x.RetryCount)
                .IsRequired();

            builder.Property(x => x.MaxRetries)
                .IsRequired();

            // Timestamps
            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.SentAt)
                .IsRequired(false);

            builder.Property(x => x.NextAttemptAt)
                .IsRequired(false);

            // Delivery attempts relationship
            builder.HasMany(x => x.DeliveryAttempts)
                .WithOne()
                .HasForeignKey(x => x.NotificationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Use the private backing field for collection access
            builder.Navigation(x => x.DeliveryAttempts)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
